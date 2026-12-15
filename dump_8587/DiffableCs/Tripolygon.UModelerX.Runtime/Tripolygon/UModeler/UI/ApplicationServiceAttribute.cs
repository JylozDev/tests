namespace Tripolygon.UModeler.UI;

[AttributeUsage(AttributeTargets::Class (4))]
public class ApplicationServiceAttribute : Attribute
{
	private RuntimePlatform[] platforms; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Type[] <ServiceTypes>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Type <Scope>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Order>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <AllowNull>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private Type <ElementType>k__BackingField; //Field offset: 0x30

	public bool AllowNull
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Type ElementType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int Order
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RuntimePlatform[] Platforms
	{
		 get { } //Length: 5
		 set { } //Length: 118
	}

	public Type Scope
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Type[] ServiceTypes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ApplicationServiceAttribute(Type[] serviceTypes) { }

	[CompilerGenerated]
	public bool get_AllowNull() { }

	[CompilerGenerated]
	public Type get_ElementType() { }

	[CompilerGenerated]
	public int get_Order() { }

	public RuntimePlatform[] get_Platforms() { }

	[CompilerGenerated]
	public Type get_Scope() { }

	[CompilerGenerated]
	public Type[] get_ServiceTypes() { }

	[CompilerGenerated]
	public void set_AllowNull(bool value) { }

	[CompilerGenerated]
	public void set_ElementType(Type value) { }

	[CompilerGenerated]
	public void set_Order(int value) { }

	public void set_Platforms(RuntimePlatform[] value) { }

	[CompilerGenerated]
	public void set_Scope(Type value) { }

}

