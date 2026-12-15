namespace Unity.Multiplayer.PlayMode;

[MovedFrom(True, "Unity.Multiplayer.Playmode", "Unity.Multiplayer.Playmode", null)]
public static class CurrentPlayer
{
	private static CurrentPlayerApi s_CurrentPlayerApi; //Field offset: 0x0

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ReloadLatestTagsOnEnterPlaymode() { }

}

