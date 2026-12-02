using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using System.Windows.Markup;

namespace BuildingUse
{
    /// <summary>
    /// The settings for this mod.
    /// </summary>
    [FileLocation("ModsSettings/" + nameof(BuildingUse) + "/" + nameof(BuildingUse))]
    [SettingsUIGroupOrder(GroupGeneral, GroupAbout)]
    [SettingsUIShowGroupName(GroupGeneral, GroupAbout)]
    public class ModSettings : ModSetting
    {
        // Group constants.
        public const string GroupGeneral = "General";
        public const string GroupAbout   = "About";

        // Whether or not settings are loaded.
        private bool _loaded = false;
        public void Loaded()
        {
            _loaded = true;
        }

        // Constructor.
        public ModSettings(IMod mod) : base(mod)
        {
            Mod.log.Info($"{nameof(ModSettings)}.{nameof(ModSettings)}");

            SetDefaults();
        }

        /// <summary>
        /// Set a default value for every setting that has a value that can change.
        /// </summary>
        public override void SetDefaults()
        {
            // It is important to set a default for every value.
            ZonedBuildingColor           = ZonedBuildingColorChoice.ThreeColors;
            ServiceBuildingColor         = ServiceBuildingColorChoice.ThreeColors;
            ProductionInfoviewColor      = ProductionInfoviewColorChoice.ThreeColors;
            ReverseColors                = false;

            CountVehiclesInUse           = true;
            CountVehiclesInMaintenance   = true;
            EfficiencyMaxColor200Percent = false;
            ProductionMaxColor200Percent = false;
        }

        // Normally, settings are saved only when the game exits normally.
        // If the game crashes, then changed settings are not saved.
        // To prevent this, every setting has a set accessor that saves all settings when the setting is changed.

        // Gradient color choices for zoned buildings (i.e. residential, commercial, industrial, and office).
        public enum ZonedBuildingColorChoice
        {
            ThreeColors,
            ZoneColor,
        }

        // The selected gradient color choice for zoned buildings.
        // When this setting changes, need to set infomode colors.
        private ZonedBuildingColorChoice _zonedBuildingColorChoice;
        [SettingsUISection(GroupGeneral)]
        public ZonedBuildingColorChoice ZonedBuildingColor
        {
            get => _zonedBuildingColorChoice;
            set { _zonedBuildingColorChoice = value; SetInfomodeColors(); Save(); }
        }

        // Gradient color choices for service buildings.
        public enum ServiceBuildingColorChoice
        {
            ThreeColors,
            Red,
            Various
        }

        // The selected gradient color choice for service buildings.
        // When this setting changes, need to set infomode colors.
        private ServiceBuildingColorChoice _serviceBuildingColorChoice;
        [SettingsUISection(GroupGeneral)]
        public ServiceBuildingColorChoice ServiceBuildingColor
        {
            get => _serviceBuildingColorChoice;
            set { _serviceBuildingColorChoice = value; SetInfomodeColors(); Save(); }
        }

        // Gradient color choices for Production infoview.
        public enum ProductionInfoviewColorChoice
        {
            ThreeColors,
            VariousGame,
            VariousResource,
        }

        // The selected gradient color choice for Production infoview.
        // When this setting changes, need to set infomode colors.
        private ProductionInfoviewColorChoice _productionInfoviewColorChoice;
        [SettingsUISection(GroupGeneral)]
        public ProductionInfoviewColorChoice ProductionInfoviewColor
        {
            get => _productionInfoviewColorChoice;
            set { _productionInfoviewColorChoice = value; SetInfomodeColors(); Save(); }
        }

        // Whether or not to reverse the colors.
        // When this setting changes, need to set infomode colors.
        private bool _reverseColors;
        [SettingsUISection(GroupGeneral)]
        public bool ReverseColors
        {
            get => _reverseColors;
            set { _reverseColors = value; SetInfomodeColors(); Save(); }
        }

        // Display mod version in settings.
        [SettingsUISection(GroupAbout)]
        public string ModVersion { get => ModAssemblyInfo.Version; }


        // Whether or not to count vehicles in use and in maintenance.
        private bool _countVehiclesInUse;
        private bool _countVehiclesInMaintenance;
        [SettingsUIHidden] public bool CountVehiclesInUse         { get => _countVehiclesInUse;         set { _countVehiclesInUse         = value; Save(); } }
        [SettingsUIHidden] public bool CountVehiclesInMaintenance { get => _countVehiclesInMaintenance; set { _countVehiclesInMaintenance = value; Save(); } }

        // Efficiency and Production max color 200 percent.
        // True means max color is 200 percent.
        // False means default of 100 percent.
        private bool _efficiencyMaxColor200Percent;
        private bool _productionMaxColor200Percent;
        [SettingsUIHidden] public bool EfficiencyMaxColor200Percent { get => _efficiencyMaxColor200Percent; set { _efficiencyMaxColor200Percent = value; Save(); } }
        [SettingsUIHidden] public bool ProductionMaxColor200Percent { get => _productionMaxColor200Percent; set { _productionMaxColor200Percent = value; Save(); } }

        /// <summary>
        /// Set infomode colors.
        /// </summary>
        private void SetInfomodeColors()
        {
            // Settings must be loaded.
            // This prevents setting infomode colors while defaults are being set and while settings are loading.
            if (_loaded)
            {
                BUInfoviewDatas.instance.SetInfomodeColors();
            }
        }

        /// <summary>
        /// Save settings.
        /// </summary>
        private void Save()
        {
            // Settings must be loaded.
            // This prevents saving while settings are being initialized.
            if (_loaded)
            {
                // For unknown reasons, calling ApplyAndSave here does not immediately write settings to the file for this mod.
                // So save settings for the game and all mods.
                // Unfortunately, this causes a very brief pause in the game.
                AssetDatabase.global.SaveSettings();
            }
        }
    }
}
