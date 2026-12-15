namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(1)]
internal static class SentryAttributeSerializer
{

	internal static void WriteAttribute(Utf8JsonWriter writer, string propertyName, SentryAttribute attribute, IDiagnosticLogger logger) { }

	internal static void WriteAttribute(Utf8JsonWriter writer, string propertyName, object value, IDiagnosticLogger logger) { }

	private static void WriteAttributeValue(Utf8JsonWriter writer, object value, string type, IDiagnosticLogger logger) { }

	private static void WriteAttributeValue(Utf8JsonWriter writer, object value, IDiagnosticLogger logger) { }

	internal static void WriteStringAttribute(Utf8JsonWriter writer, string propertyName, string value) { }

}

