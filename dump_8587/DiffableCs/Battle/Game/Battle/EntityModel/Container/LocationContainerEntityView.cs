namespace Game.Battle.EntityModel.Container;

public class LocationContainerEntityView
{
	[SerializeField]
	public int EntityId; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private ContainerEntityView <ContainerEntityView>k__BackingField; //Field offset: 0x20

	public private ContainerEntityView ContainerEntityView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LocationContainerEntityView(int entityId, ContainerEntityView view, TargetObjectView targetObjectViewLevelEditor) { }

	[CompilerGenerated]
	public ContainerEntityView get_ContainerEntityView() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_ContainerEntityView(ContainerEntityView value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

}

