namespace Tripolygon.UModelerX.Runtime;

public class RiggingBoneRegionClassifier
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Match, String> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <Classify>b__5_0(Match m) { }

	}

	private static readonly Dictionary<String, String> SideAliases; //Field offset: 0x0
	private static readonly Dictionary<String, String> HeightAliases; //Field offset: 0x8
	private static readonly HashSet<String> RequiredBoneSet; //Field offset: 0x10
	private static readonly HashSet<String> AllBoneSet; //Field offset: 0x18

	private static RiggingBoneRegionClassifier() { }

	public RiggingBoneRegionClassifier() { }

	public static string Classify(string boneKey, bool useAllBones = false) { }

}

