namespace Models.Models.CollectionTableModel;

public class CollectionTableModel : ICollectionTableModel
{
	[CompilerGenerated]
	private readonly DescriptionModel<LocationCollectionTableDescription> <DescriptionModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly GatherSettlementCollectionsModel <GatherSettlementCollectionsModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CollectionTableInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CollectionTableDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CollectionTableRewardModel <RewardModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CollectionTableSlotDescription, CollectionTableSlotModel> <SlotModels>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, IPrimitiveModel`1<Boolean>> <UpgradeSlots>k__BackingField; //Field offset: 0x48

	public override DescriptionModel<LocationCollectionTableDescription> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CollectionTableDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override GatherSettlementCollectionsModel GatherSettlementCollectionsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CollectionTableInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CollectionTableRewardModel RewardModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyDictionary<CollectionTableSlotDescription, CollectionTableSlotModel> SlotModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, IPrimitiveModel`1<Boolean>> UpgradeSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionTableModel(CollectionTableData data) { }

	public override void CreateReward(CollectionDescription collection) { }

	[CompilerGenerated]
	public override DescriptionModel<LocationCollectionTableDescription> get_DescriptionModel() { }

	[CompilerGenerated]
	public override CollectionTableDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public override GatherSettlementCollectionsModel get_GatherSettlementCollectionsModel() { }

	[CompilerGenerated]
	public override CollectionTableInitializeModel get_InitializeModel() { }

	[CompilerGenerated]
	public override HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public override CollectionTableRewardModel get_RewardModel() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<CollectionTableSlotDescription, CollectionTableSlotModel> get_SlotModels() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, IPrimitiveModel`1<Boolean>> get_UpgradeSlots() { }

	public override bool IsRewardEmpty() { }

}

