namespace Tripolygon.UModelerX.Runtime;

[AttributeUsage(AttributeTargets::Class (4))]
public class UMXModifierAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <DescriptorType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <DocumentUrl>k__BackingField; //Field offset: 0x20

	public Type DescriptorType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string DocumentUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UMXModifierAttribute() { }

	public UMXModifierAttribute(string name) { }

	[CompilerGenerated]
	public Type get_DescriptorType() { }

	[CompilerGenerated]
	public string get_DocumentUrl() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public void set_DescriptorType(Type value) { }

	[CompilerGenerated]
	public void set_DocumentUrl(string value) { }

}

