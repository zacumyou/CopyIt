using System;
using System.Collections.Generic;
using Game.Settings;
using Game.SceneFlow;
using Game.UI.Localization;
using Game.UI.Widgets;

namespace CopyIt {
 public sealed partial class Settings {
  private string language = "auto";
  [SettingsUISection("Main","Selection")]
  [SettingsUIDropdown(typeof(Settings),nameof(GetLanguages))]
  public string Language {
   get => language;
   set {
    if(language==value)return;
    language=value;
    if(ReferenceEquals(Mod.Options,this) && Mod.LocalesRegistered)
     GameManager.instance.localizationManager.ReloadActiveLocale();
   }
  }
  public DropdownItem<string>[] GetLanguages()=>Choices();
  internal string EffectiveLanguage(string game)=>Resolve(language,game);
  internal static IEnumerable<string> Languages=>names.Keys;
  static readonly Dictionary<string,string> names=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase){
   {"en-US","English"},{"ko-KR","한국어"},{"zh-HANS","简体中文"},{"zh-HANT","繁體中文"},
   {"ja-JP","日本語"},{"pt-BR","Português (Brasil)"},{"es-ES","Español"},{"fr-FR","Français"},
   {"de-DE","Deutsch"},{"ru-RU","Русский"},{"ar-SA","العربية الفصحى"},{"arz-EG","العربية المصرية"},
   {"bn-BD","বাংলা"},{"ha-NG","Hausa"},{"hi-IN","हिन्दी"},{"id-ID","Bahasa Indonesia"},
   {"mr-IN","मराठी"},{"pcm-NG","Naijá (Nigerian Pidgin)"},{"sw-KE","Kiswahili"},
   {"te-IN","తెలుగు"},{"ur-PK","اردو"},{"vi-VN","Tiếng Việt"}
  };
  internal static string Resolve(string setting,string game){
   if(setting!=null&&names.ContainsKey(setting))return setting;
   game=(game??"").Replace('_','-');
   if(names.ContainsKey(game))return game;
   string language=game.Split('-')[0].ToLowerInvariant();
   if(language=="zh")return game.IndexOf("Hant",StringComparison.OrdinalIgnoreCase)>=0||game.EndsWith("-TW",StringComparison.OrdinalIgnoreCase)||game.EndsWith("-HK",StringComparison.OrdinalIgnoreCase)||game.EndsWith("-MO",StringComparison.OrdinalIgnoreCase)?"zh-HANT":"zh-HANS";
   if(game.Equals("ar-EG",StringComparison.OrdinalIgnoreCase))return "arz-EG";
   foreach(var id in names.Keys)if(id.StartsWith(language+"-",StringComparison.OrdinalIgnoreCase))return id;
   return "en-US";
  }
  internal static DropdownItem<string>[] Choices(){
   var options=new List<DropdownItem<string>>{new DropdownItem<string>{value="auto",displayName=LocalizedString.Id("CopyIt.Option.Auto")}};
   foreach(var entry in names)options.Add(new DropdownItem<string>{value=entry.Key,displayName=LocalizedString.Value(entry.Value)});
   return options.ToArray();
  }
 }
}
