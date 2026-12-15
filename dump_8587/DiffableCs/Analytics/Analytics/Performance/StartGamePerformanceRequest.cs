namespace Analytics.Performance;

public class StartGamePerformanceRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly int <Time>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <SceneName>k__BackingField; //Field offset: 0x40

	[JsonPropertyName("label_1")]
	public string SceneName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("value_1")]
	public int Time
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public StartGamePerformanceRequest() { }

	[CompilerGenerated]
	public string get_SceneName() { }

	[CompilerGenerated]
	public int get_Time() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

	[CompilerGenerated]
	public void set_SceneName(string value) { }

	[CompilerGenerated]
	public void set_Time(int value) { }

}

