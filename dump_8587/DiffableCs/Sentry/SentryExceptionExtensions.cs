//Type is in global namespace

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SentryExceptionExtensions
{

	[Extension]
	public static void AddSentryContext(Exception ex, string name, IReadOnlyDictionary<String, Object> data) { }

	[Extension]
	public static void AddSentryTag(Exception ex, string name, string value) { }

	[Extension]
	public static void SetSentryMechanism(Exception ex, string type, string description = null, Nullable<Boolean> handled = null, Nullable<Boolean> terminal = null) { }

}

