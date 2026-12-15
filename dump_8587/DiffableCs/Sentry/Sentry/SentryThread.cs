namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public sealed class SentryThread : ISentryJsonSerializable
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SentryStackTrace> <0>__FromJson; //Field offset: 0x0

	}

	[CompilerGenerated]
	private Nullable<Int32> <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<Boolean> <Crashed>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Nullable<Boolean> <Current>k__BackingField; //Field offset: 0x22
	[CompilerGenerated]
	private Nullable<Boolean> <Main>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private SentryStackTrace <Stacktrace>k__BackingField; //Field offset: 0x28

	public Nullable<Boolean> Crashed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Boolean> Current
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Int32> Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Boolean> Main
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SentryStackTrace Stacktrace
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SentryThread() { }

	[NullableContext(1)]
	public static SentryThread FromJson(JsonElement json) { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Crashed() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Current() { }

	[CompilerGenerated]
	public Nullable<Int32> get_Id() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Main() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public SentryStackTrace get_Stacktrace() { }

	[CompilerGenerated]
	public void set_Crashed(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Current(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Id(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_Main(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Stacktrace(SentryStackTrace value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

