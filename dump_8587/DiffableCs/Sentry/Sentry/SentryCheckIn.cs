namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public class SentryCheckIn : ISentryJsonSerializable
{
	[CompilerGenerated]
	private readonly SentryId <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <MonitorSlug>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CheckInStatus <Status>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Nullable<TimeSpan> <Duration>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Release>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <Environment>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<SentryId> <TraceId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private SentryMonitorOptions <MonitorOptions>k__BackingField; //Field offset: 0x68

	public Nullable<TimeSpan> Duration
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Environment
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SentryId Id
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	internal SentryMonitorOptions MonitorOptions
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	[Nullable(1)]
	public string MonitorSlug
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
	}

	public string Release
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CheckInStatus Status
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	internal Nullable<SentryId> TraceId
	{
		[CompilerGenerated]
		internal get { } //Length: 17
		[CompilerGenerated]
		internal set { } //Length: 14
	}

	[NullableContext(1)]
	public SentryCheckIn(string monitorSlug, CheckInStatus status, Nullable<SentryId> sentryId = null) { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_Duration() { }

	[CompilerGenerated]
	public string get_Environment() { }

	[CompilerGenerated]
	public SentryId get_Id() { }

	[CompilerGenerated]
	internal SentryMonitorOptions get_MonitorOptions() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_MonitorSlug() { }

	[CompilerGenerated]
	public string get_Release() { }

	[CompilerGenerated]
	public CheckInStatus get_Status() { }

	[CompilerGenerated]
	internal Nullable<SentryId> get_TraceId() { }

	[CompilerGenerated]
	public void set_Duration(Nullable<TimeSpan> value) { }

	[CompilerGenerated]
	public void set_Environment(string value) { }

	[CompilerGenerated]
	internal void set_MonitorOptions(SentryMonitorOptions value) { }

	[CompilerGenerated]
	public void set_Release(string value) { }

	[CompilerGenerated]
	internal void set_TraceId(Nullable<SentryId> value) { }

	[NullableContext(1)]
	private static string ToSnakeCase(CheckInStatus status) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

