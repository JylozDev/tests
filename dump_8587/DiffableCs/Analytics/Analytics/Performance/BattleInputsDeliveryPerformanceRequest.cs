namespace Analytics.Performance;

public class BattleInputsDeliveryPerformanceRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly string <ConnectionId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Location>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <Cluster>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <UnsentInputs>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <Ping>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly int <InputLoss>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly float <PacketLoss>k__BackingField; //Field offset: 0x5C

	[JsonPropertyName("label_3")]
	public string Cluster
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("label_1")]
	public string ConnectionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("value_3")]
	public int InputLoss
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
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
	public float PacketLoss
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("value_2")]
	public int Ping
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("value_1")]
	public int UnsentInputs
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public BattleInputsDeliveryPerformanceRequest() { }

	[CompilerGenerated]
	public string get_Cluster() { }

	[CompilerGenerated]
	public string get_ConnectionId() { }

	[CompilerGenerated]
	public int get_InputLoss() { }

	[CompilerGenerated]
	public string get_Location() { }

	[CompilerGenerated]
	public float get_PacketLoss() { }

	[CompilerGenerated]
	public int get_Ping() { }

	[CompilerGenerated]
	public int get_UnsentInputs() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

	[CompilerGenerated]
	public void set_Cluster(string value) { }

	[CompilerGenerated]
	public void set_ConnectionId(string value) { }

	[CompilerGenerated]
	public void set_InputLoss(int value) { }

	[CompilerGenerated]
	public void set_Location(string value) { }

	[CompilerGenerated]
	public void set_PacketLoss(float value) { }

	[CompilerGenerated]
	public void set_Ping(int value) { }

	[CompilerGenerated]
	public void set_UnsentInputs(int value) { }

}

