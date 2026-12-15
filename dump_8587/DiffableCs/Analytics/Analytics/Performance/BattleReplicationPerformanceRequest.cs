namespace Analytics.Performance;

public class BattleReplicationPerformanceRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly string <DisconnectReason>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Location>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <Cluster>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <Wholes>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <DataStalls>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly int <DataStallsMs>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly float <Seconds>k__BackingField; //Field offset: 0x5C

	[JsonPropertyName("label_3")]
	public string Cluster
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("value_2")]
	public int DataStalls
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("value_3")]
	public int DataStallsMs
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("label_1")]
	public string DisconnectReason
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("label_2")]
	public string Location
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("x1")]
	public float Seconds
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("value_1")]
	public int Wholes
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public BattleReplicationPerformanceRequest() { }

	[CompilerGenerated]
	public string get_Cluster() { }

	[CompilerGenerated]
	public int get_DataStalls() { }

	[CompilerGenerated]
	public int get_DataStallsMs() { }

	[CompilerGenerated]
	public string get_DisconnectReason() { }

	[CompilerGenerated]
	public string get_Location() { }

	[CompilerGenerated]
	public float get_Seconds() { }

	[CompilerGenerated]
	public int get_Wholes() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

	[CompilerGenerated]
	public void set_Cluster(string value) { }

	[CompilerGenerated]
	public void set_DataStalls(int value) { }

	[CompilerGenerated]
	public void set_DataStallsMs(int value) { }

	[CompilerGenerated]
	public void set_DisconnectReason(string value) { }

	[CompilerGenerated]
	public void set_Location(string value) { }

	[CompilerGenerated]
	public void set_Seconds(float value) { }

	[CompilerGenerated]
	public void set_Wholes(int value) { }

}

