namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(1)]
public sealed class Browser : ISentryJsonSerializable, ICloneable<Browser>, IUpdatable<Browser>, IUpdatable
{
	public const string Type = "browser"; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private string <Version>k__BackingField; //Field offset: 0x18

	[Nullable(2)]
	public string Name
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	[Nullable(2)]
	public string Version
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public Browser() { }

	internal Browser Clone() { }

	public static Browser FromJson(JsonElement json) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Name() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Version() { }

	private override Browser Sentry.Internal.ICloneable<Sentry.Protocol.Browser>.Clone() { }

	private override void Sentry.Internal.IUpdatable.UpdateFrom(object source) { }

	private override void Sentry.Internal.IUpdatable<Sentry.Protocol.Browser>.UpdateFrom(Browser source) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Name(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Version(string value) { }

	internal void UpdateFrom(Browser source) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger _) { }

}

