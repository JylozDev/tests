namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class PersistedSessionUpdate : ISentryJsonSerializable
{
	[CompilerGenerated]
	private readonly SessionUpdate <Update>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Nullable<DateTimeOffset> <PauseTimestamp>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <PendingUnhandled>k__BackingField; //Field offset: 0x30

	public Nullable<DateTimeOffset> PauseTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public bool PendingUnhandled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SessionUpdate Update
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PersistedSessionUpdate(SessionUpdate update, Nullable<DateTimeOffset> pauseTimestamp, bool pendingUnhandled = false) { }

	public static PersistedSessionUpdate FromJson(JsonElement json) { }

	[CompilerGenerated]
	public Nullable<DateTimeOffset> get_PauseTimestamp() { }

	[CompilerGenerated]
	public bool get_PendingUnhandled() { }

	[CompilerGenerated]
	public SessionUpdate get_Update() { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

