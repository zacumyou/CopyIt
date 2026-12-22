// Use the native bulldozer's definitions and apply the resulting deletion preview.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Game.Common;
using Game.Prefabs;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;

namespace CopyIt
{
    public partial class CopyTool
    {
        private int deleteStage, deleteFrames;
        private readonly HashSet<Entity> deleteTargets = new HashSet<Entity>();
        private bool deletionRetried;
        internal bool Deleting => deleteStage != 0;

        private void RequestDeletion()
        {
            if(Copying || Deleting || pressed || regionCommitting || polygonWorld.Count>0 || selected.Count==0)return;
            deleteTargets.Clear();
            foreach(var e in selected)
            {
                if(IsValidDeleteTarget(e))deleteTargets.Add(e);
            }
            if(deleteTargets.Count==0){Status=L10n.Message("CopyIt.Text.32A203E169");return;}
            ResetRegion();Eyedropper=false;hover=Entity.Null;
            deleteStage=1;deleteFrames=0;deletionRetried=false;Status=L10n.Message("CopyIt.Text.0EC08C7562", (deleteTargets.Count));
            Diagnostics.Event("deletion.request",$"count={deleteTargets.Count}");
        }

        private bool IsValidDeleteTarget(Entity entity) =>
            Live(entity) && EntityManager.HasComponent<PrefabRef>(entity);

        // KO: UI 콜백에서는 예약만 합니다. ECB 사용은 ToolUpdate 안에서만 허용됩니다.
        // EN: UI only queues the request. Run command-buffer work exclusively in ToolUpdate.
        private bool UpdateDeletion()
        {
            if(!Deleting)return false;
            if(deleteStage==3)
            {
                int remaining=deleteTargets.Count(Live),total=deleteTargets.Count;
                if(remaining>0 && ++deleteFrames<8)return true;
                Status=remaining==0?L10n.Message("CopyIt.Text.E172DB15E6", (total)):L10n.Message("CopyIt.Text.B48672794D", (total-remaining), (total));
                Diagnostics.Event("deletion.result",$"requested={total} remaining={remaining}");
                if(remaining<total && !sound.IsEmptyIgnoreFilter)
                    World.GetOrCreateSystemManaged<Game.Audio.AudioManager>().PlayUISound(sound.GetSingleton<ToolUXSoundSettingsData>().m_BulldozeSound);
                selected.RemoveWhere(e=>!Live(e));sampleCandidates.Clear();SyncHighlights();
                deleteStage=0;deleteTargets.Clear();return true;
            }
            if(cancelAction.WasPressedThisFrame()){AbortDeletion(L10n.Message("CopyIt.Text.00E70F2681"));return true;}
            if(deleteTargets.RemoveWhere(e=>!IsValidDeleteTarget(e))>0)
            {
                if(deleteTargets.Count==0){AbortDeletion(L10n.Message("CopyIt.Text.01C59A6A3A"));return true;}
                if(deleteStage==2){RebuildDeletion();return true;}
            }
            if(deleteStage==1)
            {
                BuildDeleteDefinitions();deleteStage=2;deleteFrames=0;return true;
            }
            if(++deleteFrames<3)return true;
            allTemps.CompleteDependency();
            var found=new HashSet<Entity>();
            var nativeDeletes=new HashSet<Entity>();
            using(var entities=allTemps.ToEntityArray(Allocator.Temp))
                foreach(var e in entities)
                {
                    var t=EntityManager.GetComponentData<Temp>(e);
                    if((t.m_Flags&TempFlags.Delete)==0 || !Live(t.m_Original))continue;
                    nativeDeletes.Add(t.m_Original);
                    if(deleteTargets.Contains(t.m_Original))found.Add(t.m_Original);
                }
            // Follow the native bulldozer's validation, independently of copy placement.
            bool originalDeleted=m_OriginalDeletedSystem.GetOriginalDeletedResult(0);
            if(originalDeleted && !deletionRetried)
            {
                deletionRetried=true;
                RebuildDeletion();
                return true;
            }
            bool blockingError=HasBlockingDeletionError();
            if(!DeletionPreview.CanApply(nativeDeletes.Count,originalDeleted,blockingError))
            {
                if(!originalDeleted && !blockingError && deleteFrames<8)return true;
                Diagnostics.Event("deletion.validation",$"selected={deleteTargets.Count} found={found.Count} native={nativeDeletes.Count} stale={originalDeleted} blockingError={blockingError}");
                AbortDeletion(L10n.Message("CopyIt.Text.23525559A3"));return true;
            }
            Diagnostics.Event("deletion.apply",$"selected={deleteTargets.Count} found={found.Count} native={nativeDeletes.Count} related={nativeDeletes.Count-found.Count}");
            applyMode=ApplyMode.Apply;
            DestroyDefinitions(GetDefinitionQuery(),m_ToolOutputBarrier,default).Complete();
            deleteStage=3;deleteFrames=0;Status=L10n.Message("CopyIt.Text.EC445FA6D5");return true;
        }

        private bool HasBlockingDeletionError()
        {
            if(m_ToolSystem.ignoreErrors)return false;
            m_ErrorQuery.CompleteDependency();
            using(var entities=m_ErrorQuery.ToEntityArray(Allocator.Temp))
                foreach(var entity in entities)
                {
                    if(!EntityManager.HasComponent<Temp>(entity))continue;
                    var temp=EntityManager.GetComponentData<Temp>(entity);
                    if((temp.m_Flags & TempFlags.Delete)!=0 ||
                       EntityManager.HasComponent<Game.Events.OnFire>(temp.m_Original))return true;
                }
            return false;
        }

        private void RebuildDeletion()
        {
            applyMode=ApplyMode.Clear;
            DestroyDefinitions(GetDefinitionQuery(),m_ToolOutputBarrier,default).Complete();
            deleteStage=1;
            deleteFrames=0;
        }
        private void AbortDeletion(string reason)
        {
            Diagnostics.Event("deletion.cancel",$"stage={deleteStage} frames={deleteFrames} reason={reason}");
            applyMode=ApplyMode.Clear;
            DestroyDefinitions(GetDefinitionQuery(),m_ToolOutputBarrier,default).Complete();
            deleteStage=0;deleteTargets.Clear();Status=reason;
        }

        private object DeleteComponentLookup<T>() where T:unmanaged,IComponentData => GetComponentLookup<T>(true);
        private object DeleteBufferLookup<T>() where T:unmanaged,IBufferElementData => GetBufferLookup<T>(true);

        private void BuildDeleteDefinitions()
        {
            EntityManager.CompleteAllTrackedJobs();
            // KO: 비공개 API는 Mod의 Game.dll 해시 검사 아래에서만 사용하며 모든 필드를 검사합니다.
            // EN: This private API is protected by Mod's exact Game.dll hash guard; reject unknown fields.
            var type=typeof(BulldozeToolSystem).GetNestedType("CreateDefinitionsJob",BindingFlags.NonPublic);
            if(type==null)throw new NotSupportedException("Native bulldozer generator unavailable");
            object job=Activator.CreateInstance(type);
            using(var points=new NativeList<ControlPoint>(deleteTargets.Count,Allocator.Temp))
            using(var commands=new EntityCommandBuffer(Allocator.Temp))
            {
                foreach(var e in deleteTargets)points.Add(new ControlPoint{m_OriginalEntity=e});
                foreach(var field in type.GetFields(BindingFlags.Public|BindingFlags.Instance))
                {
                    object value;
                    if(field.Name=="m_EditorMode")value=false;
                    else if(field.Name=="m_Mode")value=BulldozeToolSystem.Mode.MainElements;
                    else if(field.Name=="m_State")value=Enum.Parse(field.FieldType,"Default");
                    else if(field.Name=="m_ControlPoints")value=points;
                    else if(field.Name=="m_CommandBuffer")value=commands;
                    else if(field.FieldType.IsGenericType && (field.FieldType.GetGenericTypeDefinition()==typeof(ComponentLookup<>) || field.FieldType.GetGenericTypeDefinition()==typeof(BufferLookup<>)))
                    {
                        string method=field.FieldType.GetGenericTypeDefinition()==typeof(ComponentLookup<>)?nameof(DeleteComponentLookup):nameof(DeleteBufferLookup);
                        value=typeof(CopyTool).GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).MakeGenericMethod(field.FieldType.GetGenericArguments()[0]).Invoke(this,null);
                    }
                    else throw new NotSupportedException("Unknown bulldozer field: "+field.Name);
                    field.SetValue(job,value);
                }
                type.GetMethod("Execute",Type.EmptyTypes).Invoke(job,null);
                // KO/EN: 생성 실패 시 명령 버퍼를 버려 원본을 보존 / Discard the buffer on generation failure.
                commands.Playback(EntityManager);
            }
            Diagnostics.Event("deletion.preview",$"count={deleteTargets.Count}");
        }
    }
}
