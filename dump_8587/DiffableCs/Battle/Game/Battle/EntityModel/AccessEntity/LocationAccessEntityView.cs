namespace Game.Battle.EntityModel.AccessEntity;

public class LocationAccessEntityView
{
	[SerializeField]
	public int EntityId; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private AccessEntityView <AccessEntityView>k__BackingField; //Field offset: 0x20

	public private AccessEntityView AccessEntityView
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

	public LocationAccessEntityView(int entityId, AccessEntityView view, TargetObjectView targetObjectView) { }

	[CompilerGenerated]
	public AccessEntityView get_AccessEntityView() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_AccessEntityView(AccessEntityView value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

}

