namespace Analytics.Performance;

public class ChangeScenePerformanceRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly int <Time>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <From>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <To>k__BackingField; //Field offset: 0x48

	[JsonPropertyName("label_1")]
	public string From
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

	[JsonPropertyName("label_2")]
	public string To
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ChangeScenePerformanceRequest() { }

	[CompilerGenerated]
	public string get_From() { }

	[CompilerGenerated]
	public int get_Time() { }

	[CompilerGenerated]
	public string get_To() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

	[CompilerGenerated]
	public void set_From(string value) { }

	[CompilerGenerated]
	public void set_Time(int value) { }

	[CompilerGenerated]
	public void set_To(string value) { }

}

