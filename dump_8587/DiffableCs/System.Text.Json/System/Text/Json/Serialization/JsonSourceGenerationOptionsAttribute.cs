namespace System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False)]
[Nullable(0)]
[NullableContext(2)]
public sealed class JsonSourceGenerationOptionsAttribute : JsonAttribute
{
	[CompilerGenerated]
	private bool <AllowOutOfOrderMetadataProperties>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <AllowTrailingCommas>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private Type[] <Converters>k__BackingField; //Field offset: 0x18

	public bool AllowOutOfOrderMetadataProperties
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AllowTrailingCommas
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Type[] Converters
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public JsonSourceGenerationOptionsAttribute() { }

	[CompilerGenerated]
	public void set_AllowOutOfOrderMetadataProperties(bool value) { }

	[CompilerGenerated]
	public void set_AllowTrailingCommas(bool value) { }

	[CompilerGenerated]
	public void set_Converters(Type[] value) { }

}

