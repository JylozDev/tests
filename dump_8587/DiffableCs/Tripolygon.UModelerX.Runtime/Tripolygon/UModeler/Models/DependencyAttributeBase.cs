namespace Tripolygon.UModeler.Models;

public abstract class DependencyAttributeBase : Attribute
{
	[CompilerGenerated]
	private bool <SupressWarning>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Order>k__BackingField; //Field offset: 0x14

	public int Order
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool SupressWarning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected DependencyAttributeBase() { }

	[CompilerGenerated]
	public int get_Order() { }

	[CompilerGenerated]
	public bool get_SupressWarning() { }

	[CompilerGenerated]
	public void set_Order(int value) { }

	[CompilerGenerated]
	public void set_SupressWarning(bool value) { }

}

