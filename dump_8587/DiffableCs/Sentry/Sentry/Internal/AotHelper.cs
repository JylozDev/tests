namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class AotHelper
{
	internal const string AvoidAtRuntime = "Non-trimmable code is avoided at runtime"; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly bool <IsTrimmed>k__BackingField; //Field offset: 0x0

	internal static bool IsTrimmed
	{
		[CompilerGenerated]
		internal get { } //Length: 78
	}

	private static AotHelper() { }

	[NullableContext(2)]
	[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
	internal static bool CheckIsTrimmed(IDiagnosticLogger logger = null) { }

	[CompilerGenerated]
	internal static bool get_IsTrimmed() { }

	private static bool TryGetBoolean(string key, out bool value) { }

}

