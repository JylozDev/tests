namespace System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets::Field (256), AllowMultiple = False)]
[Nullable(0)]
[NullableContext(1)]
public class JsonStringEnumMemberNameAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x10

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public JsonStringEnumMemberNameAttribute(string name) { }

	[CompilerGenerated]
	public string get_Name() { }

}

