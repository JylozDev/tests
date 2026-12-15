namespace Game.Global.Settings;

public static class SettingsLimitsRules
{

	private static void Clamp(IPrimitiveModel<Single> setting, Vector2 range, float defaultValue) { }

	private static bool IsPresetStreamingMipmapsMemoryBudget(int budget, SettingsPreset preset) { }

	private static void ResetHiddenKeyboardMouseBattleAssistance(SettingsModel settings, SettingsPreset preset) { }

	private static void ResetUndefined(IPrimitiveModel<Int32> setting, TEnum defaultValue) { }

	public static void Restrict(SettingsModel settings, SettingsPreset preset, ResolutionViewDescription resolutionViewDescription, DeviceId deviceId) { }

}

