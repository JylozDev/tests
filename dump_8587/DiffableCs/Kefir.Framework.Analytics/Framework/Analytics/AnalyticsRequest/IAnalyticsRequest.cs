namespace Framework.Analytics.AnalyticsRequest;

[NullableContext(1)]
public interface IAnalyticsRequest
{

	public string Tag
	{
		 get { } //Length: 0
	}

	public string get_Tag() { }

	public void Write(ref CsvWriter writer) { }

}

