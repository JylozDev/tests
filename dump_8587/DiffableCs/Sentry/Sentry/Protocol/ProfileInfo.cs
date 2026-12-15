namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(2)]
internal sealed class ProfileInfo : ISentryJsonSerializable
{
	[CompilerGenerated]
	private SentryId <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(1)]
	private DebugMeta <DebugMeta>k__BackingField; //Field offset: 0x20
	[Nullable(1)]
	private readonly SentryContexts _contexts; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(1)]
	private SampleProfile <Profile>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <Environment>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <Platform>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <Release>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private SentryTransaction <Transaction>k__BackingField; //Field offset: 0x60

	[Nullable(1)]
	public SentryContexts Contexts
	{
		[NullableContext(1)]
		 get { } //Length: 5
		[NullableContext(1)]
		 set { } //Length: 30
	}

	[Nullable(1)]
	public DebugMeta DebugMeta
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	public string Environment
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private SentryId EventId
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string Platform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(1)]
	public SampleProfile Profile
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	public string Release
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DateTimeOffset StartTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SentryTransaction Transaction
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProfileInfo() { }

	[NullableContext(1)]
	public SentryContexts get_Contexts() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public DebugMeta get_DebugMeta() { }

	[CompilerGenerated]
	public string get_Environment() { }

	[CompilerGenerated]
	public SentryId get_EventId() { }

	[CompilerGenerated]
	public string get_Platform() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public SampleProfile get_Profile() { }

	[CompilerGenerated]
	public string get_Release() { }

	[CompilerGenerated]
	public DateTimeOffset get_StartTimestamp() { }

	[CompilerGenerated]
	public SentryTransaction get_Transaction() { }

	[NullableContext(1)]
	public void set_Contexts(SentryContexts value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_DebugMeta(DebugMeta value) { }

	[CompilerGenerated]
	public void set_Environment(string value) { }

	[CompilerGenerated]
	private void set_EventId(SentryId value) { }

	[CompilerGenerated]
	public void set_Platform(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_Profile(SampleProfile value) { }

	[CompilerGenerated]
	public void set_Release(string value) { }

	[CompilerGenerated]
	public void set_StartTimestamp(DateTimeOffset value) { }

	[CompilerGenerated]
	public void set_Transaction(SentryTransaction value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

