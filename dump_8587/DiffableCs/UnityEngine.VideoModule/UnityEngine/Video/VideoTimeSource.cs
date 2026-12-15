namespace UnityEngine.Video;

[Obsolete("VideoTimeSource is deprecated. Use TimeUpdateMode instead. (UnityUpgradable) -> VideoTimeUpdateMode")]
[RequiredByNativeCode]
public enum VideoTimeSource : int
{
	AudioDSPTimeSource = 0,
	GameTimeSource = 1,
}

