namespace DevToDev.Core.Internal.Backends.Json.ABTests;

internal class ExpirationDateConverter : JsonConverter<ABTestsExperimentConditionJson[]>
{

	public ExpirationDateConverter() { }

	private ABTestsExperimentConditionJson CreateCondition(string eventCode, string key, object value) { }

	private ABTestsExperimentConditionJson[] GetConditions(string eventCode, JObject conditionJObject, string parentKey) { }

	public virtual ABTestsExperimentConditionJson[] ReadJson(JsonReader reader, Type objectType, ABTestsExperimentConditionJson[] existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, ABTestsExperimentConditionJson[] value, JsonSerializer serializer) { }

}

