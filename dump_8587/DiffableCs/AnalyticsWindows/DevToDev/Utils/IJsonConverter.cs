namespace DevToDev.Utils;

internal interface IJsonConverter
{

	public string ToJson(IReadOnlyDictionary<String, Object> parameters) { }

	public string ToJson(DTDFinishProgressionEventParameters parameters) { }

	public string ToJson(DTDStartProgressionEventParameters parameters) { }

	public string ToJson(DTDAnalyticsConfiguration configuration) { }

}

