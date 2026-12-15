namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Class (4))]
public class UMPropertyGroupAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Category>k__BackingField; //Field offset: 0x18

	public string Category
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

	public UMPropertyGroupAttribute() { }

	public UMPropertyGroupAttribute(string name) { }

	public UMPropertyGroupAttribute(Type type) { }

	[CompilerGenerated]
	public string get_Category() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public void set_Category(string value) { }

}

