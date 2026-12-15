namespace Sentry.PlatformAbstractions;

[Nullable(0)]
[NullableContext(1)]
public static class FrameworkInfo
{
	[CompilerGenerated]
	private static readonly IReadOnlyDictionary<Int32, String> <NetFxReleaseVersionMap>k__BackingField; //Field offset: 0x0

	public static IReadOnlyDictionary<Int32, String> NetFxReleaseVersionMap
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static FrameworkInfo() { }

	[CompilerGenerated]
	public static IReadOnlyDictionary<Int32, String> get_NetFxReleaseVersionMap() { }

	public static IEnumerable<FrameworkInstallation> GetInstallations() { }

	[NullableContext(2)]
	public static FrameworkInstallation GetLatest(int clr) { }

}

