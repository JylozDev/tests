namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal static class UnityStackTraceParser
{
	private const string AtFileMarker = " (at "; //Field offset: 0x0

	private static SentryStackFrame CreateBasicStackFrame(string functionName) { }

	public static List<SentryStackFrame> Parse(string stackTrace, SentryOptions options) { }

	private static ValueTuple<String, Int32> ParseFileLocation(string location) { }

	private static SentryStackFrame ParseStackFrame(string stackFrameLine, IDiagnosticLogger logger = null) { }

	private static string StripZeroes(string filename) { }

	private static string TryResolveFileNameForMono(string fileName) { }

}

