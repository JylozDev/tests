namespace UnityEngine.Timeline;

internal static class BlendUtility
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<TimelineClip> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <ComputeBlendsFromOverlaps>b__1_0(TimelineClip c1, TimelineClip c2) { }

	}


	public static void ComputeBlendsFromOverlaps(TimelineClip[] clips) { }

	private static bool Overlaps(TimelineClip blendOut, TimelineClip blendIn) { }

	private static void UpdateClipIntersection(TimelineClip blendOutClip, TimelineClip blendInClip) { }

}

