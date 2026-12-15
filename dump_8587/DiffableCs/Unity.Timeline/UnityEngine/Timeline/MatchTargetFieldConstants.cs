namespace UnityEngine.Timeline;

[Extension]
internal static class MatchTargetFieldConstants
{
	public const MatchTargetFields All = 63; //Field offset: 0x0
	public const MatchTargetFields None = 0; //Field offset: 0x0
	public const MatchTargetFields Position = 7; //Field offset: 0x0
	public const MatchTargetFields Rotation = 56; //Field offset: 0x0

	[Extension]
	public static bool HasAny(MatchTargetFields me, MatchTargetFields fields) { }

	[Extension]
	public static MatchTargetFields Toggle(MatchTargetFields me, MatchTargetFields flag) { }

}

