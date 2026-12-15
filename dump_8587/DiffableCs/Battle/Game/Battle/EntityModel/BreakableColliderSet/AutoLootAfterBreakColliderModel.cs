namespace Game.Battle.EntityModel.BreakableColliderSet;

public class AutoLootAfterBreakColliderModel
{
	private const float _spareTime = 0,3; //Field offset: 0x0
	[CompilerGenerated]
	private int <AutoLootEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IEntityModel <AutoLootEntity>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private BreakableColliderModel <BreakableCollider>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private float <AutoLootEndTs>k__BackingField; //Field offset: 0x28

	public private float AutoLootEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private IEntityModel AutoLootEntity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int AutoLootEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private BreakableColliderModel BreakableCollider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsTrackingLoot
	{
		 get { } //Length: 8
	}

	public AutoLootAfterBreakColliderModel() { }

	public void Discard() { }

	[CompilerGenerated]
	public float get_AutoLootEndTs() { }

	[CompilerGenerated]
	public IEntityModel get_AutoLootEntity() { }

	[CompilerGenerated]
	public int get_AutoLootEntityId() { }

	[CompilerGenerated]
	public BreakableColliderModel get_BreakableCollider() { }

	public bool get_IsTrackingLoot() { }

	[CompilerGenerated]
	private void set_AutoLootEndTs(float value) { }

	[CompilerGenerated]
	private void set_AutoLootEntity(IEntityModel value) { }

	[CompilerGenerated]
	private void set_AutoLootEntityId(int value) { }

	[CompilerGenerated]
	private void set_BreakableCollider(BreakableColliderModel value) { }

	public void Start(IEntityModel autoLootEntity, BreakableColliderModel breakableCollider) { }

}

