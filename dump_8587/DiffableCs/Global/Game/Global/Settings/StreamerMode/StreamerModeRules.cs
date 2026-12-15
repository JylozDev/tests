namespace Game.Global.Settings.StreamerMode;

public static class StreamerModeRules
{

	public static StreamerSoftware GetStreamerSoftware(GameSettingsModel settings) { }

	public static IStreamerSoftwareClient GetStreamerSoftwareClient(StreamerSoftware streamerSoftware) { }

	public static bool IsDialogVisible(IScreenModel dialog) { }

	public static bool ShouldHideWhileCapturing(GameSettingsModel settings, StreamerModeModel streamerModeModel) { }

}

