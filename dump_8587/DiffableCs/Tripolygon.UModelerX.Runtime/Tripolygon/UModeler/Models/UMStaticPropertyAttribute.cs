namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = True, Inherited = True)]
public class UMStaticPropertyAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <TypeName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly String[] <PropertyNames>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Type <StaticType>k__BackingField; //Field offset: 0x20

	public String[] PropertyNames
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal Type StaticType
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public string TypeName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UMStaticPropertyAttribute(string typeName, String[] propertyNames) { }

	public UMStaticPropertyAttribute(Type staticType, String[] propertyNames) { }

	[CompilerGenerated]
	public String[] get_PropertyNames() { }

	[CompilerGenerated]
	internal Type get_StaticType() { }

	[CompilerGenerated]
	public string get_TypeName() { }

	internal bool Verify(UMPropertyDescriptor descriptor) { }

}

