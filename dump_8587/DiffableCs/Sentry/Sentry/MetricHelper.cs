namespace Sentry;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class MetricHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal KeyValuePair<String, String>[] <.cctor>b__22_0() { }

	}

	private static readonly RandomValuesFactory Random; //Field offset: 0x0
	private const int RollupInSeconds = 10; //Field offset: 0x0
	private const string InvalidMetricKeyOrNameCharactersPattern = "[^\w\-.]+"; //Field offset: 0x0
	private const string InvalidTagKeyCharactersPattern = "[^\w\-.\/]+"; //Field offset: 0x0
	private const string InvalidMetricUnitCharactersPattern = "[^\w]+"; //Field offset: 0x0
	private static readonly DateTimeOffset UnixEpoch; //Field offset: 0x8
	private static readonly Regex InvalidMetricKeyOrNameCharacters; //Field offset: 0x18
	private static readonly Regex InvalidTagKeyCharacters; //Field offset: 0x20
	private static readonly Regex InvalidMetricUnitCharacters; //Field offset: 0x28
	internal static double FlushShift; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1, 1})]
	private static readonly Lazy<KeyValuePair`2<String, String>[]> LazyTagValueReplacements; //Field offset: 0x38

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	private static KeyValuePair<String, String>[] TagValueReplacements
	{
		private get { } //Length: 112
	}

	private static MetricHelper() { }

	[CompilerGenerated]
	internal static string <GetTagsKey>g__EscapeString|21_0(string input, Char[] charsToEscape) { }

	private static KeyValuePair<String, String>[] get_TagValueReplacements() { }

	internal static DateTimeOffset GetCutoff() { }

	[Extension]
	internal static long GetDayBucketKey(DateTimeOffset timestamp) { }

	public static string GetMetricBucketKey(MetricType type, string metricKey, MeasurementUnit unit, IDictionary<String, String> tags) { }

	internal static string GetTagsKey(IDictionary<String, String> tags) { }

	[Extension]
	internal static long GetTimeBucketKey(DateTimeOffset timestamp) { }

	internal static string SanitizeMetricKeyOrName(string input) { }

	internal static string SanitizeMetricUnit(string input) { }

	internal static string SanitizeTagKey(string input) { }

	internal static string SanitizeTagValue(string input) { }

}

