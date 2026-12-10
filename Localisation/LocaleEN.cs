using System.Collections.Generic;
using Colossal;
using RemoveAbandonedCarsSetting = RemoveAbandonedCars.Settings.RemoveAbandonedCarsSetting;

namespace RemoveAbandonedCars.Localisation
{
    public class LocaleEN : IDictionarySource
    {
        private readonly RemoveAbandonedCarsSetting m_Setting;

        public LocaleEN(RemoveAbandonedCarsSetting setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "RemoveAbandonedCars" },
                { m_Setting.GetOptionTabLocaleID(RemoveAbandonedCarsSetting.kSection), "Traffic" },


                { m_Setting.GetOptionGroupLocaleID(RemoveAbandonedCarsSetting.kButtonGroup0), "Trailer Removal" },

                { m_Setting.GetOptionLabelLocaleID(nameof(RemoveAbandonedCarsSetting.ToggleDeletionOfAbandonedTrailers)), "Enable Deletion of Abandoned Trailers" },
                { m_Setting.GetOptionDescLocaleID(nameof(RemoveAbandonedCarsSetting.ToggleDeletionOfAbandonedTrailers)), "When checked, it removes abandoned trailers from middle of streets. Those trailers obstruct traffic flow and make congestions." },


                { m_Setting.GetOptionGroupLocaleID(RemoveAbandonedCarsSetting.kButtonGroup1), "Dummy Traffic" },

                { m_Setting.GetOptionLabelLocaleID(nameof(RemoveAbandonedCarsSetting.ToggleTrafficSpawnerAIState)), "Disable Dummy Traffic Spawner" },
                { m_Setting.GetOptionDescLocaleID(nameof(RemoveAbandonedCarsSetting.ToggleTrafficSpawnerAIState)), "When checked, completely halts the game engine from spawning brand new background dummy traffic across your map boundaries." },

                { m_Setting.GetOptionLabelLocaleID(nameof(RemoveAbandonedCarsSetting.Button)), "Delete parked dummy vehicles" },
                { m_Setting.GetOptionDescLocaleID(nameof(RemoveAbandonedCarsSetting.Button)), "Clears all dummy parked vehicles on map." },

                { m_Setting.GetOptionLabelLocaleID(nameof(RemoveAbandonedCarsSetting.DeletionDummyStatusDisplay)), "Current Process Status" },
                { m_Setting.GetOptionDescLocaleID(nameof(RemoveAbandonedCarsSetting.DeletionDummyStatusDisplay)), "Shows whether the background system is actively scanning and deleting vehicles." },

                { m_Setting.GetOptionLabelLocaleID(nameof(RemoveAbandonedCarsSetting.TotalDummyDeletedDisplay)), "Total Cleared Vehicles" },
                { m_Setting.GetOptionDescLocaleID(nameof(RemoveAbandonedCarsSetting.TotalDummyDeletedDisplay)), "The total accumulated count of dummy traffic vehicles wiped out from outside connections since running. Those vehicles were parked inside the city somewhere!" },


                { m_Setting.GetOptionGroupLocaleID(RemoveAbandonedCarsSetting.kButtonGroup2), "Parked Vehicles" },

                { m_Setting.GetOptionLabelLocaleID(nameof(RemoveAbandonedCarsSetting.SlotDivisorSlider)), "Increase amount of parkings" },
                { m_Setting.GetOptionDescLocaleID(nameof(RemoveAbandonedCarsSetting.SlotDivisorSlider)), "It multiplies amount of available parkings per parking building.\n\nHigher values increase parking capacity (1x = Vanilla, 7x = Maximum density)\n\nNote: It increases not only paking facilities capacity but also Residential and Industry parking capacity at same time!" },

                { m_Setting.GetOptionLabelLocaleID(nameof(RemoveAbandonedCarsSetting.Button2)), "Delete unspawned parked vehicles" },
                { m_Setting.GetOptionDescLocaleID(nameof(RemoveAbandonedCarsSetting.Button2)), "Clears all not spawned parked vehicles on map." },

                { m_Setting.GetOptionLabelLocaleID(nameof(RemoveAbandonedCarsSetting.DeletionParkedStatusDisplay)), "Current Process Status" },
                { m_Setting.GetOptionDescLocaleID(nameof(RemoveAbandonedCarsSetting.DeletionParkedStatusDisplay)), "Shows whether the background system is actively scanning and deleting vehicles." },

                { m_Setting.GetOptionLabelLocaleID(nameof(RemoveAbandonedCarsSetting.TotalParkedDeletedDisplay)), "Total Cleared Vehicles" },
                { m_Setting.GetOptionDescLocaleID(nameof(RemoveAbandonedCarsSetting.TotalParkedDeletedDisplay)), "The total accumulated count of not spawned parking vehicles wiped out from whole city since running. Those vehicles were parked inside some building somewhere!" },
            };
        }

        public void Unload()
        {

        }
    }
}
