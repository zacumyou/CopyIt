using CopyIt;
using Game.SceneFlow;
using System.Runtime.CompilerServices;

var manager=GameManager.instance.localizationManager;
foreach(var failAt in new[]{0,2,3}){
    var mod=(Mod)RuntimeHelpers.GetUninitializedObject(typeof(Mod));
    mod.OnDispose();
    manager.Added=manager.Removed=0;
    manager.FailAt=failAt;
    Diagnostics.Error=null;
    mod.OnLoad(new Game.UpdateSystem());
    // In the all-registered case the fixture deliberately fails the real game hash check.
    if(Diagnostics.Error==null || (failAt==3 && !Diagnostics.Error.Message.Contains("Game DLL changed")))
        throw new Exception("Unexpected load result: "+Diagnostics.Error);
    mod.OnDispose();mod.OnDispose();
    if(manager.Added!=failAt || manager.Removed!=failAt || manager.Active.Count!=0 ||
       Mod.Options!=null || Mod.Ready || Mod.LocalesRegistered || Settings.Registered!=0)
        throw new Exception("Partial-load cleanup failed at "+failAt);
}
Console.WriteLine("PASS: constructor bypass, dispose before load, partial and full locale registration rollback, repeated disposal.");
namespace CopyIt {
 internal static class Diagnostics {public static Exception Error;public static void Start(){}public static void Stop(){}public static void Event(string a,string b=null){}public static void Failure(string a,Exception b)=>Error=b;}
 internal class Settings {public static int Registered;public Settings(Mod m){}public static string[] Languages=>new[]{"en-US","ko-KR","fr-FR"};public void PrepareToolSettings(){}public void RegisterKeyBindings(){}public void RegisterInOptionsUI()=>Registered++;public void UnregisterInOptionsUI()=>Registered--;}
 internal class Locale {public Locale(Settings s,string id){}}
 class CopyTool {public void Deactivate(){}} class CopyInputSystem {public void Release(){}}
 class CopyVisibilityRefreshSystem{} class CopyVisibilitySystem{} class CopyNetworkHideSystem{} class CopyNetworkPublishSystem{} class CopyDefinitionSystem{} class CopyUI{}
}
namespace Game.Modding {public interface IMod{}}
namespace Game.Tools {public class ToolSystem{} public class CourseSplitSystem{} public class GenerateNodesSystem{} public class GenerateObjectsSystem{}}
namespace Game {public enum SystemUpdatePhase {ToolUpdate,ModificationEnd,PostTool,Modification1,UIUpdate}public class UpdateSystem {public void UpdateAt<T>(SystemUpdatePhase p){}public void UpdateBefore<T>(SystemUpdatePhase p){}public void UpdateBefore<T,U>(SystemUpdatePhase p){}}}
namespace Game.SceneFlow {
 internal class GameManager {public static readonly GameManager instance=new();public readonly Manager localizationManager=new();}
 internal class Manager {
  public int FailAt,Added,Removed;
  public Dictionary<string,Locale> Active=new();
  public IEnumerable<string> GetSupportedLocales()=>new[]{"en-US"};
  public void AddSource(string id,Locale s){if(Added==FailAt)throw new InvalidOperationException("Injected registration failure");Active.Add(id,s);Added++;}
  public void RemoveSource(string id,Locale s){if(Active[id]!=s)throw new Exception("Wrong source");Active.Remove(id);Removed++;}
 }
}
namespace Colossal.IO.AssetDatabase {internal class AssetDatabase {public static AssetDatabase global=>new();public void LoadSettings(string id,Settings value,Settings defaults){}}}
namespace Unity.Entities {public class World {public static World DefaultGameObjectInjectionWorld=>null;public bool IsCreated=>false;public T GetExistingSystemManaged<T>() where T:class=>null;}}
