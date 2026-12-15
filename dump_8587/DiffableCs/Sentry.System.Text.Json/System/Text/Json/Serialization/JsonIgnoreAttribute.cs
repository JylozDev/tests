namespace System.Text.Json.Serialization;

[AttributeUsage(384, AllowMultiple = False)]
internal sealed class JsonIgnoreAttribute : JsonAttribute
{
	[CompilerGenerated]
	private JsonIgnoreCondition <Condition>k__BackingField; //Field offset: 0x10

	public JsonIgnoreCondition Condition
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonIgnoreAttribute() { }

	[CompilerGenerated]
	public JsonIgnoreCondition get_Condition() { }

	[CompilerGenerated]
	public void set_Condition(JsonIgnoreCondition value) { }

}

