namespace Sentry.Protocol;

internal sealed class SampleProfile : ISentryJsonSerializable
{
	internal class Sample : ISentryJsonSerializable
	{
		public ulong Timestamp; //Field offset: 0x10
		public int ThreadId; //Field offset: 0x18
		public int StackId; //Field offset: 0x1C

		public Sample() { }

		[NullableContext(1)]
		public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal GrowableArray<Sample> Samples; //Field offset: 0x10
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal GrowableArray<SentryStackFrame> Frames; //Field offset: 0x20
	internal GrowableArray<GrowableArray`1<Int32>> Stacks; //Field offset: 0x30
	[Nullable(1)]
	internal List<SentryThread> Threads; //Field offset: 0x40

	public SampleProfile() { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

