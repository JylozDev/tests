namespace Game.Battle.Entities.LocationDefenseBlock;

public class LocationDefenseBlockEntityView
{
	[CompilerGenerated]
	[SerializeField]
	private int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocationDefenseBlockView <DefenseBlockView>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20

	public private LocationDefenseBlockView DefenseBlockView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LocationDefenseBlockEntityView(int entityId, LocationDefenseBlockView view, TargetObjectView targetObjectView) { }

	[CompilerGenerated]
	public LocationDefenseBlockView get_DefenseBlockView() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_DefenseBlockView(LocationDefenseBlockView value) { }

	[CompilerGenerated]
	private void set_EntityId(int value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

}

