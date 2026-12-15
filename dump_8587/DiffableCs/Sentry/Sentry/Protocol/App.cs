namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(2)]
public sealed class App : ISentryJsonSerializable, ICloneable<App>, IUpdatable<App>, IUpdatable
{
	[Nullable(1)]
	public const string Type = "app"; //Field offset: 0x0
	[CompilerGenerated]
	private string <Identifier>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <StartTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Hash>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <BuildType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <Version>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <Build>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Nullable<Int64> <Memory>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Nullable<Boolean> <InForeground>k__BackingField; //Field offset: 0x68

	public string Build
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string BuildType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Hash
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Identifier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<Boolean> InForeground
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Int64> Memory
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<DateTimeOffset> StartTime
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public string Version
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public App() { }

	[NullableContext(1)]
	internal App Clone() { }

	[NullableContext(1)]
	public static App FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_Build() { }

	[CompilerGenerated]
	public string get_BuildType() { }

	[CompilerGenerated]
	public string get_Hash() { }

	[CompilerGenerated]
	public string get_Identifier() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_InForeground() { }

	[CompilerGenerated]
	public Nullable<Int64> get_Memory() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public Nullable<DateTimeOffset> get_StartTime() { }

	[CompilerGenerated]
	public string get_Version() { }

	[NullableContext(1)]
	private override App Sentry.Internal.ICloneable<Sentry.Protocol.App>.Clone() { }

	[NullableContext(1)]
	private override void Sentry.Internal.IUpdatable.UpdateFrom(object source) { }

	[NullableContext(1)]
	private override void Sentry.Internal.IUpdatable<Sentry.Protocol.App>.UpdateFrom(App source) { }

	[CompilerGenerated]
	public void set_Build(string value) { }

	[CompilerGenerated]
	public void set_BuildType(string value) { }

	[CompilerGenerated]
	public void set_Hash(string value) { }

	[CompilerGenerated]
	public void set_Identifier(string value) { }

	[CompilerGenerated]
	public void set_InForeground(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Memory(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_StartTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_Version(string value) { }

	[NullableContext(1)]
	internal void UpdateFrom(App source) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger _) { }

}

