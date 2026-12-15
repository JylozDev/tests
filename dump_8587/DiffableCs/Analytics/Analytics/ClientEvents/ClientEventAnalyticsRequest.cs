namespace Analytics.ClientEvents;

public class ClientEventAnalyticsRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly string <Location>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ClientEventTag <EventTag>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly long <Authority>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <Label1>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly string <Label2>k__BackingField; //Field offset: 0x58

	[JsonPropertyName("authority")]
	public long Authority
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("tag")]
	public ClientEventTag EventTag
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[JsonPropertyName("label_1")]
	public string Label1
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("label_2")]
	public string Label2
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("location")]
	public string Location
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClientEventAnalyticsRequest(string location, ClientEventTag eventTag, long authority, ClientEventLabel label1 = 0, string label2 = null) { }

	public ClientEventAnalyticsRequest(string location, ClientEventTag eventTag, long authority, string label1, string label2) { }

	[CompilerGenerated]
	public long get_Authority() { }

	[CompilerGenerated]
	public ClientEventTag get_EventTag() { }

	[CompilerGenerated]
	public string get_Label1() { }

	[CompilerGenerated]
	public string get_Label2() { }

	[CompilerGenerated]
	public string get_Location() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

}

