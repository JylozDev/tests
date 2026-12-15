namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class InAppExcludeRegexes
{
	private const string LibMonoSgenPattern = "(^|[/\\])([^/\\]*libmonosgen[^/\\]*)$"; //Field offset: 0x0
	private const string LibXamarinPattern = "(^|[/\\])([^/\\]*libxamarin[^/\\]*)$"; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly Regex <LibMonoSgen>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly Regex <LibXamarin>k__BackingField; //Field offset: 0x8

	internal static Regex LibMonoSgen
	{
		[CompilerGenerated]
		internal get { } //Length: 78
	}

	internal static Regex LibXamarin
	{
		[CompilerGenerated]
		internal get { } //Length: 79
	}

	private static InAppExcludeRegexes() { }

	[CompilerGenerated]
	internal static Regex get_LibMonoSgen() { }

	[CompilerGenerated]
	internal static Regex get_LibXamarin() { }

}

