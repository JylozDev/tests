namespace Analytics.Performance;

public class SpawnMemoryPerformanceRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly int <Memory>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Location>k__BackingField; //Field offset: 0x40

	[JsonPropertyName("label_1")]
	public string Location
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("value_1")]
	public int Memory
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SpawnMemoryPerformanceRequest() { }

	[CompilerGenerated]
	public string get_Location() { }

	[CompilerGenerated]
	public int get_Memory() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

	[CompilerGenerated]
	public void set_Location(string value) { }

	[CompilerGenerated]
	public void set_Memory(int value) { }

}

