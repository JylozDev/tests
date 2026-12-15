namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Class (4))]
public class UMPropertyTypeAttribute : Attribute
{
	[CompilerGenerated]
	private readonly Type <PropertyType>k__BackingField; //Field offset: 0x10

	public Type PropertyType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UMPropertyTypeAttribute(Type propertyType) { }

	[CompilerGenerated]
	public Type get_PropertyType() { }

}

