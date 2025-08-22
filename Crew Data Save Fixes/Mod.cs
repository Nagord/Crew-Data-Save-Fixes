using PulsarModLoader;
using HarmonyLib;
using System.Reflection;
using System;

namespace CrewDataSaveFixes
{
    public class Mod : PulsarMod
    {
        public override string Version => MyPluginInfo.PLUGIN_VERSION;

        public override string Author => MyPluginInfo.PLUGIN_AUTHORS;

        public override string Name => MyPluginInfo.USERS_PLUGIN_NAME;

        public override string LongDescription => MyPluginInfo.PLUGIN_DESCRIPTION;

        public override string HarmonyIdentifier()
        {
            return MyPluginInfo.PLUGIN_GUID;
        }

        public Mod()
        {
            CheckTalentsMod();
        }

        private static void CheckTalentsMod()
        {
            //Pulls method if the talents mod exists
            Type type = AccessTools.TypeByName("Talents.Framework.HelperMethods");
            if (type != null)
            {
                MethodInfo method = type.GetMethod("Override63TranspilerPatch");
                if (method != null)
                {
                    TalentCountMethod = method;
                }
            }
        }

        private static MethodInfo TalentCountMethod = null;
        internal static int GetTalentCount()
        {
            //Checks if the method exists and returns the modded value if so
            //it is not done via caching a value at the creation of the mod instance to prevent load order dependency
            if (TalentCountMethod != null)
            {
                return (int)TalentCountMethod.Invoke(null, null);
            }
            return 64;
        }
    }
}
/*
//All Saved during game save
//Caches Created on PLGLobal.EnterNewGame
//
//Talents
//Loaded in UpdateNewPlayerTalentsAndInventoryFromSaveData
//
//Patches
// - Saves on player leave
// - Subtracts from saved on spend
// - Adds to Saved on level up
//
//
//
//Survival Bonus Counter
//Loaded in UpdateNewPlayerTalentsAndInventoryFromSaveData.
//Note - Gets increased and decreased properly, but is reloaded every time a player joins.
//
//Patches 
// - Loads during PLGLobal.EnterNewGame
// - Saves SBCs before they get overwritten.
//
//Inventory
//Loaded in UpdateNewPlayerTalentsAndInventoryFromSaveData
//
//Patches
// - Saves on player leave
// - Set to default inventory if count = 0. PlayerDefaultInventoryItemsPatch, SurvivalBonusCounterCacheUpdatePatch
//
//
*/