// KO: 게임 단축키 설정과 한국어/영어 옵션 설명을 등록합니다.
// EN: Registers native key bindings and Korean/English option descriptions.
using System.Collections.Generic;
using System.Linq;
using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Input;
using Game.Modding;
using Game.Settings;

namespace CopyIt
{
    [FileLocation("CopyIt")]
    [SettingsUIMouseAction("Select",ActionType.Button,rebindOptions:RebindOptions.None,modifierOptions:ModifierOptions.Ignore)]
    public sealed partial class Settings : ModSetting
    {
        public Settings(IMod mod):base(mod) {}
        [SettingsUIKeyboardBinding(BindingKeyboard.C,"Copy",ctrl:true)]
        [SettingsUISection("Main","Keys")]
        public ProxyBinding CopyKey {get;set;}
        [SettingsUIMouseBinding("Select")]
        [SettingsUIBindingMimic(InputManager.kToolMap,"Apply")]
        [SettingsUIHidden]
        public ProxyBinding SelectKey {get;set;}
        [SettingsUISection("Main","Info")]
        public string LogFolder => Diagnostics.PathName ?? "Game Logs/CopyIt";
        [SettingsUISection("Main","Selection")]
        public bool ResetToolSettingsOnStartup {get;set;}
        [SettingsUIHidden] public int LastSelectionMode {get;set;}
        [SettingsUIHidden] public int LastFilters {get;set;} = 255;
        [SettingsUIHidden] public bool LastIncludeUnderground {get;set;}
        [SettingsUIHidden] public int LastHeightMode {get;set;}
        [SettingsUIHidden] public bool LastCompact {get;set;}

        // KO: 초기화는 모드 시작 때만 적용하여 같은 실행 중의 최근 선택은 유지합니다.
        // EN: Reset only on mod startup, preserving choices throughout the current session.
        internal void PrepareToolSettings()
        {
            if(ResetToolSettingsOnStartup) ResetToolSettings();
            LastSelectionMode=LastSelectionMode>=0&&LastSelectionMode<=2?LastSelectionMode:0;
            LastFilters=LastFilters>=0&&LastFilters<=255?LastFilters:255;
            LastHeightMode=LastHeightMode>=0&&LastHeightMode<=2?LastHeightMode:0;
        }
        private void ResetToolSettings()
        {
            LastSelectionMode=0;LastFilters=255;LastIncludeUnderground=false;
            LastHeightMode=0;LastCompact=false;
        }
        public override void SetDefaults()
        {
            Language="auto";
            ResetToolSettingsOnStartup=false;
            ResetToolSettings();
        }
    }
    internal sealed class Locale : IDictionarySource
    {
        private readonly Settings settings; private readonly string language;
        internal Locale(Settings settings,string language) {this.settings=settings;this.language=language;}
        public IEnumerable<KeyValuePair<string,string>> ReadEntries(IList<IDictionaryEntryError> errors,Dictionary<string,int> indexCounts)
        {
            var entries=Catalog.For(settings.EffectiveLanguage(language));
            return new Dictionary<string,string> {
                [settings.GetSettingsLocaleID()]="Copy It",
                [settings.GetBindingMapLocaleID()]="Copy It",
                [settings.GetBindingKeyLocaleID(nameof(Settings.CopyKey))]=entries["CopyIt.Option.CopySelection"],
                [settings.GetBindingKeyLocaleID(nameof(Settings.SelectKey))]=entries["CopyIt.Option.Select"],
                [settings.GetOptionTabLocaleID("Main")]=entries["CopyIt.Option.Copy"],
                [settings.GetOptionGroupLocaleID("Keys")]=entries["CopyIt.Option.Keys"],
                [settings.GetOptionGroupLocaleID("Info")]=entries["CopyIt.Option.Diagnostics"],
                [settings.GetOptionGroupLocaleID("Selection")]=entries["CopyIt.Option.Preferences"],
                [settings.GetOptionLabelLocaleID(nameof(Settings.ResetToolSettingsOnStartup))]=entries["CopyIt.Option.Reset"],
                [settings.GetOptionDescLocaleID(nameof(Settings.ResetToolSettingsOnStartup))]=entries["CopyIt.Option.ResetDesc"],
                [settings.GetOptionLabelLocaleID(nameof(Settings.CopyKey))]=entries["CopyIt.Option.CopySelection"],
                [settings.GetOptionDescLocaleID(nameof(Settings.CopyKey))]=entries["CopyIt.Option.CopyKeyDesc"],
                [settings.GetOptionLabelLocaleID(nameof(Settings.LogFolder))]=entries["CopyIt.Option.EventLog"],
                [settings.GetOptionDescLocaleID(nameof(Settings.LogFolder))]=entries["CopyIt.Option.EventLogDesc"],
                [settings.GetOptionLabelLocaleID(nameof(Settings.Language))]=entries["CopyIt.Option.Language"],
                [settings.GetOptionDescLocaleID(nameof(Settings.Language))]=entries["CopyIt.Option.LanguageDesc"]
            }.Concat(entries);
        }
        public void Unload() {}
    }
}

