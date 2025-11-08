[![](https://img.shields.io/badge/-Nagord-111111?style=just-the-label&logo=github&labelColor=24292f)](https://github.com/Nagord)
![](https://img.shields.io/badge/Game%20Version-1.2.07-111111?style=flat&labelColor=24292f&color=111111)
[![](https://img.shields.io/discord/458244416562397184.svg?&logo=discord&logoColor=ffffff&style=flat&label=Discord&labelColor=24292f&color=111111)](https://discord.gg/j3Pydn6 "Pulsar Crew Matchup Server")

# Crew Data Save Fixes

Version 1.1.1  
For Game Version 1.2.07  
Developed by Dragon, OnHyex  
Requires: PulsarModLoader-0.12.3

---------------------

### ❓ Why This Mod Exists
This mod was developed to fix bugs related to crew save data in Pulsar: Lost Colony. Currently Talents, Survival Bonus Health, and Player Inventory Loadouts are saved per class IF a player is currently playing as the class. When a game save is loaded, this data is cached and applied to new players as they join, and it does not update.

There are issues where joining players get the health, talents, and inventory loadouts from the last time the game was saved then loaded. Often the crew has leveled up, but the joining player still has the total talent points from many levels in the past. They also get the bonus health of the last player, which could be a good thing (already maxed), but often is undesirable as the player had negative health. If the player successfully fixes these issues then leaves (or loses connection), upon rejoining they are back to ground zero.

---------------------

### 💡 Functions - Fixes issues related to class data saving.

- Prevents the survival bonus counter from being overridden by cached save data.
- Caches talent points on player leave.
- Caches unspent talent points.
- Caches inventory loadouts on player leave
- Saves all of the above, even without players.

### 🎮 Client Usage

- Install

### 👥 Multiplayer Functionality

- ✅ Host
  - Only the host needs this mod.

---------------------

## 🔧 Install Instructions - **Install following the normal Pulsar modding procedure.**

- Have PulsarModLoader installed
- Drag and drop `CrewDataSaveFixes.dll` into `\PULSARLostColony\Mods`
