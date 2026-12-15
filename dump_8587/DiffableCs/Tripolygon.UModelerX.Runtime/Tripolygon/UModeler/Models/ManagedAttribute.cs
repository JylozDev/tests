namespace Tripolygon.UModeler.Models;

[AttributeUsage(320)]
public class ManagedAttribute : DependencyAttributeBase
{
	[CompilerGenerated]
	private readonly bool <CanInitialize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <CanDispose>k__BackingField; //Field offset: 0x19

	public bool CanDispose
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanInitialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ManagedAttribute() { }

	protected ManagedAttribute(bool canInitialize, bool canDispose) { }

	[CompilerGenerated]
	public bool get_CanDispose() { }

	[CompilerGenerated]
	public bool get_CanInitialize() { }

}

