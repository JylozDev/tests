namespace Analytics;

public abstract class AnalyticsRequest
{
	[CompilerGenerated]
	private readonly string <Tag>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <EventTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Platform>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <GameVersion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Uid>k__BackingField; //Field offset: 0x30

	[JsonPropertyName("eventtime")]
	public private long EventTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	[JsonPropertyName("game_version")]
	public private string GameVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[JsonPropertyName("platform")]
	public private string Platform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[JsonPropertyName("tag_name")]
	public string Tag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("uid")]
	public private string Uid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected AnalyticsRequest(string tag) { }

	[CompilerGenerated]
	public long get_EventTime() { }

	[CompilerGenerated]
	public string get_GameVersion() { }

	[CompilerGenerated]
	public string get_Platform() { }

	[CompilerGenerated]
	public string get_Tag() { }

	[CompilerGenerated]
	public string get_Uid() { }

	public abstract JsonTypeInfo GetJsonTypeInfo() { }

	[CompilerGenerated]
	private void set_EventTime(long value) { }

	[CompilerGenerated]
	private void set_GameVersion(string value) { }

	[CompilerGenerated]
	private void set_Platform(string value) { }

	[CompilerGenerated]
	private void set_Uid(string value) { }

	internal void SetCommonFields(long ts, string platform, string version, string uid) { }

}

