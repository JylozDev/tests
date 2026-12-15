namespace Sentry.Protocol;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal class SentryAttributes : Dictionary<String, SentryAttribute>, ISentryJsonSerializable
{

	public SentryAttributes() { }

	public SentryAttributes(int capacity) { }

	public void SetAttribute(string key, TAttribute value) { }

	internal void SetAttribute(string key, string value) { }

	internal void SetAttribute(string key, char value) { }

	internal void SetAttribute(string key, int value) { }

	internal void SetAttributes(IEnumerable<KeyValuePair`2<String, Object>> attributes) { }

	internal void SetAttributes(ReadOnlySpan<KeyValuePair`2<String, Object>> attributes) { }

	internal void SetDefaultAttributes(SentryOptions options, SdkVersion sdk) { }

	public bool TryGetAttribute(string key, out TAttribute value) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

