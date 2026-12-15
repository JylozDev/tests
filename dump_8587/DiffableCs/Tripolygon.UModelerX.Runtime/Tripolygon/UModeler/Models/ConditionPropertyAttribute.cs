namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Property (128))]
public sealed class ConditionPropertyAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ConditionPropertyType <Type>k__BackingField; //Field offset: 0x18

	public string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ConditionPropertyType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ConditionPropertyAttribute(string propertyName) { }

	[CompilerGenerated]
	public string get_PropertyName() { }

	[CompilerGenerated]
	public ConditionPropertyType get_Type() { }

	[CompilerGenerated]
	public void set_Type(ConditionPropertyType value) { }

}

