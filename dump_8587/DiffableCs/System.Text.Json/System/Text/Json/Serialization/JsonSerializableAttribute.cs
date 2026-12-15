namespace System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = True)]
[Nullable(0)]
[NullableContext(2)]
public sealed class JsonSerializableAttribute : JsonAttribute
{
	[CompilerGenerated]
	private string <TypeInfoPropertyName>k__BackingField; //Field offset: 0x10

	public string TypeInfoPropertyName
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[NullableContext(1)]
	public JsonSerializableAttribute(Type type) { }

	[CompilerGenerated]
	public void set_TypeInfoPropertyName(string value) { }

}

