namespace Analytics.Performance;

public class EosProductUserIdPerformanceRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly string <ProductUserId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Error>k__BackingField; //Field offset: 0x40

	[JsonPropertyName("label_2")]
	public string Error
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("label_1")]
	public string ProductUserId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EosProductUserIdPerformanceRequest() { }

	[CompilerGenerated]
	public string get_Error() { }

	[CompilerGenerated]
	public string get_ProductUserId() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

	[CompilerGenerated]
	public void set_Error(string value) { }

	[CompilerGenerated]
	public void set_ProductUserId(string value) { }

}

