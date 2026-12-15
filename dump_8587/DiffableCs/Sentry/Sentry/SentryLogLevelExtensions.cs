namespace Sentry;

[Extension]
[Nullable(0)]
[NullableContext(2)]
internal static class SentryLogLevelExtensions
{

	[CompilerGenerated]
	internal static SentryLogLevel <FromValue>g__Overflow|1_1(int value, IDiagnosticLogger logger) { }

	[CompilerGenerated]
	internal static SentryLogLevel <FromValue>g__Underflow|1_0(int value, IDiagnosticLogger logger) { }

	[CompilerGenerated]
	internal static ValueTuple<String, Nullable`1<Int32>> <ToSeverityTextAndOptionalSeverityNumber>g__Overflow|0_1(SentryLogLevel level, IDiagnosticLogger logger) { }

	[CompilerGenerated]
	internal static ValueTuple<String, Nullable`1<Int32>> <ToSeverityTextAndOptionalSeverityNumber>g__Underflow|0_0(SentryLogLevel level, IDiagnosticLogger logger) { }

	internal static SentryLogLevel FromValue(int value, IDiagnosticLogger logger) { }

	[Extension]
	internal static ValueTuple<String, Nullable`1<Int32>> ToSeverityTextAndOptionalSeverityNumber(SentryLogLevel level, IDiagnosticLogger logger) { }

}

