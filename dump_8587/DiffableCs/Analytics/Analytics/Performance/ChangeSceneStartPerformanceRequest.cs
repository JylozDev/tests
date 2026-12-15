namespace Analytics.Performance;

public class ChangeSceneStartPerformanceRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly string <From>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <To>k__BackingField; //Field offset: 0x40

	[JsonPropertyName("label_1")]
	public string From
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("label_2")]
	public string To
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ChangeSceneStartPerformanceRequest() { }

	[CompilerGenerated]
	public string get_From() { }

	[CompilerGenerated]
	public string get_To() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

	[CompilerGenerated]
	public void set_From(string value) { }

	[CompilerGenerated]
	public void set_To(string value) { }

}

