namespace Analytics.Performance;

public class LocationFpsPerformanceRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly int <Fps>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Location>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <Point>k__BackingField; //Field offset: 0x48

	[JsonPropertyName("value_1")]
	public int Fps
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("label_1")]
	public string Location
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("label_2")]
	public string Point
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocationFpsPerformanceRequest() { }

	[CompilerGenerated]
	public int get_Fps() { }

	[CompilerGenerated]
	public string get_Location() { }

	[CompilerGenerated]
	public string get_Point() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

	[CompilerGenerated]
	public void set_Fps(int value) { }

	[CompilerGenerated]
	public void set_Location(string value) { }

	[CompilerGenerated]
	public void set_Point(string value) { }

}

