namespace UnityEngine.Timeline;

[Extension]
public static class TrackAssetExtensions
{

	[Extension]
	internal static void ComputeBlendsFromOverlaps(TrackAsset asset, bool force = false) { }

	[Extension]
	public static GroupTrack GetGroup(TrackAsset asset) { }

	[Extension]
	public static void SetGroup(TrackAsset asset, GroupTrack group) { }

}

