using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ColonyCommands {

	// Where players cannot be hurt by other players (shots, rockets, blasts of any weapon mod, e.g. Better Modern
	// Weapons). Spawn = the spawn area and the custom protected areas, claims = the banner areas of the colonies.
	public enum EPlayerProtection {
		[Description("Spawn only (spawn area and custom protected areas)")] SpawnOnly,
		[Description("Spawn and claims (banner areas)")] SpawnAndClaims,
		[Description("Claims only (banner areas)")] ClaimsOnly,
		[Description("None - everybody can be hurt by every player everywhere (players and colonists)")] None
	}

	public class ModConfig {
		public int SpawnProtectionRange = 200;
		public int BannerProtectionRange = 100;
		public bool ShowJoinPopup = true;
		public bool ShowJoinChatMessage = true;
		public bool ProtectionIncludesHeightCheck = true;
		[JsonConverter(typeof(StringEnumConverter))]
		public EPlayerProtection PlayerProtection = EPlayerProtection.SpawnAndClaims;
		public bool ProtectColonists = false;
		public bool RespawnGriefedColonists = true;
		public int ColonistLimit = 0;
		public int ColonistLimitCheckSeconds = 30;
		public int ColonistLimitMaxKillPerIteration = 500;
		public List<int> ColonistTierLimits = new List<int>();
		public List<List<int>> ColonistPerColonyTierLimits = new List<List<int>>();
		public float ColonyColonistLimitTierCheckSeconds;
		public int ColonyColonistLimitTierWarnTimes;
		public Dictionary<Colony, int> ColonyColonistLimitTiers = new Dictionary<Colony, int>();
		public int OnlineBackupIntervalHours;
		public List<CustomProtectionArea> CustomAreas = new List<CustomProtectionArea>();
		public int NpcKillsJailThreshold;
		public int NpcKillsKickThreshold;
		public int NpcKillsBanThreshold;
		public bool EnableWarpCommand;
		public int WarDuration = 2 * 60 * 60; // 2 hours
		public int StartupGracePeriod = 0;
	}

}
