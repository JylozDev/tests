namespace Models.Utils.Extensions;

[Extension]
public static class BattleSettingsExtension
{

	[Extension]
	public static BattleSettingsDescription GetBattleSettings(BattleSettingsConfig config, BattleModeDescription battleMode, BattlePartyModeDescription battlePartyMode, LocationDescription location) { }

	private static BattleSettingsDescription GetBattleSettingsByParams(BattleSettingsConfig config, BattleModeDescription battleMode, BattlePartyModeDescription battlePartyMode, LocationDescription location) { }

	private static BattleSettingsDescription GetMatchmakingBattleSettings(IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription> battleSettingsDictionary, BattleModeDescription battleMode, LocationDescription location, BattlePartyModeDescription battlePartyMode) { }

	[Extension]
	public static bool TryGetBattleSettings(BattleSettingsConfig config, BattleModeDescription battleMode, BattlePartyModeDescription battlePartyMode, LocationDescription location, out BattleSettingsDescription battleSettings) { }

}

