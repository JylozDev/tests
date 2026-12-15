namespace Utils.UiState;

[AttributeUsage(AttributeTargets::Field (256))]
public class EnumInfoAttribute : Attribute
{
	[CompilerGenerated]
	private readonly Type <Enum>k__BackingField; //Field offset: 0x10

	public Type Enum
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EnumInfoAttribute(Type enum) { }

	[CompilerGenerated]
	public Type get_Enum() { }

}

