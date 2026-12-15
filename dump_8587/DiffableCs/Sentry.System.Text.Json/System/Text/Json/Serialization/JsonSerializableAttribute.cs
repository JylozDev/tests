namespace System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = True)]
[Nullable(0)]
[NullableContext(2)]
internal sealed class JsonSerializableAttribute : JsonAttribute
{
	[CompilerGenerated]
	private string <TypeInfoPropertyName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private JsonSourceGenerationMode <GenerationMode>k__BackingField; //Field offset: 0x18

	public JsonSourceGenerationMode GenerationMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string TypeInfoPropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[NullableContext(1)]
	public JsonSerializableAttribute(Type type) { }

	[CompilerGenerated]
	public JsonSourceGenerationMode get_GenerationMode() { }

	[CompilerGenerated]
	public string get_TypeInfoPropertyName() { }

	[CompilerGenerated]
	public void set_GenerationMode(JsonSourceGenerationMode value) { }

	[CompilerGenerated]
	public void set_TypeInfoPropertyName(string value) { }

}

