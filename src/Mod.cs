// KO: 게임 업데이트 단계에 각 시스템을 등록합니다. 다른 게임 DLL에서는 안전하게 중지합니다.
// EN: Registers systems in native update phases; an unreviewed game DLL fails closed.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using Colossal.IO.AssetDatabase;
using Game;
using Game.Modding;
using Game.SceneFlow;
using Unity.Entities;

namespace CopyIt
{
    public sealed class Mod : IMod
    {
        internal static Settings Options;
        internal static bool Ready;
        // ModManager creates IMod with GetUninitializedObject, skipping field initializers.
        private Dictionary<string,Locale> locales;
        private bool registeredOptions;
        internal static bool LocalesRegistered;
        // KO: 2026-11-12 배치·불도저 API 재검토. 기존 검토 빌드도 유지합니다.
        // EN: Placement/bulldozer APIs reviewed 2026-11-12; retain the previous reviewed build.
        internal const string TestedGameHash = "F076DF4B70AA0F21A80345E03A052CA2273BC6754F41DAB7E63D837837A43745";
        internal const string PreviousGameHash = "AAEE15C4FA41C130ABAA1183840667E4FAAE531D67E8A9FA7536618EFFA2F86A";
        public void OnLoad(UpdateSystem updateSystem)
        {
            if(locales!=null)return;
            locales=new Dictionary<string,Locale>(StringComparer.OrdinalIgnoreCase);
            try
            {
                Diagnostics.Start();
                Ready=false;
                Options = new Settings(this);
                AssetDatabase.global.LoadSettings("CopyIt", Options, new Settings(this));
                Options.PrepareToolSettings();
                Options.RegisterKeyBindings(); Options.RegisterInOptionsUI();
                registeredOptions=true;
                var manager=GameManager.instance.localizationManager;
                foreach(var id in manager.GetSupportedLocales().Union(Settings.Languages,StringComparer.OrdinalIgnoreCase).ToArray()){
                    var source=new Locale(Options,id);
                    manager.AddSource(id,source);
                    locales.Add(id,source);
                }
                LocalesRegistered=true;
                string hash;
                using(var sha=SHA256.Create()) using(var stream=File.OpenRead(typeof(Game.Tools.ToolSystem).Assembly.Location))
                    hash=BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");
                Diagnostics.Event("game.compatibility", hash);
                if(hash!=TestedGameHash && hash!=PreviousGameHash) throw new InvalidOperationException($"Game DLL changed; Copy It needs compatibility review. Reviewed {TestedGameHash} or {PreviousGameHash}, actual {hash}.");
                updateSystem.UpdateAt<CopyVisibilityRefreshSystem>(SystemUpdatePhase.ToolUpdate);
                updateSystem.UpdateBefore<CopyVisibilitySystem>(SystemUpdatePhase.ModificationEnd);
                updateSystem.UpdateAt<CopyTool>(SystemUpdatePhase.ToolUpdate);
                updateSystem.UpdateBefore<CopyNetworkHideSystem,Game.Tools.CourseSplitSystem>(SystemUpdatePhase.PostTool);
                updateSystem.UpdateBefore<CopyNetworkPublishSystem,Game.Tools.GenerateNodesSystem>(SystemUpdatePhase.Modification1);
                updateSystem.UpdateBefore<CopyDefinitionSystem,Game.Tools.GenerateObjectsSystem>(SystemUpdatePhase.Modification1);
                updateSystem.UpdateAt<CopyInputSystem>(SystemUpdatePhase.UIUpdate);
                updateSystem.UpdateAt<CopyUI>(SystemUpdatePhase.UIUpdate);
                Ready=true;
                Diagnostics.Event("mod.loaded");
            }
            catch(Exception e) { Diagnostics.Failure("mod.load.failed", e); OnDispose(); }
        }
        public void OnDispose()
        {
            var registered=locales;
            if(registered==null)return;
            locales=null;
            LocalesRegistered=false;
            Ready=false;
            var world=World.DefaultGameObjectInjectionWorld;
            if(world!=null && world.IsCreated){
                Cleanup(()=>world.GetExistingSystemManaged<CopyTool>()?.Deactivate());
                Cleanup(()=>world.GetExistingSystemManaged<CopyInputSystem>()?.Release());
            }
            foreach(var pair in registered)
                Cleanup(()=>GameManager.instance?.localizationManager?.RemoveSource(pair.Key,pair.Value));
            if(registeredOptions)Cleanup(()=>Options?.UnregisterInOptionsUI());
            registeredOptions=false;
            Options=null;
            Cleanup(Diagnostics.Stop);
        }
        private static void Cleanup(Action action)
        {
            try { action(); }
            catch(Exception e){ Diagnostics.Failure("mod.dispose.failed",e); }
        }
    }
}

