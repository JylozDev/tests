namespace Models.Models.CollectionTableModel;

public interface ICollectionTableModel
{

	public DescriptionModel<LocationCollectionTableDescription> DescriptionModel
	{
		 get { } //Length: 0
	}

	public CollectionTableDestroyModel DestroyModel
	{
		 get { } //Length: 0
	}

	public GatherSettlementCollectionsModel GatherSettlementCollectionsModel
	{
		 get { } //Length: 0
	}

	public CollectionTableInitializeModel InitializeModel
	{
		 get { } //Length: 0
	}

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
	{
		 get { } //Length: 0
	}

	public CollectionTableRewardModel RewardModel
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<CollectionTableSlotDescription, CollectionTableSlotModel> SlotModels
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, IPrimitiveModel`1<Boolean>> UpgradeSlots
	{
		 get { } //Length: 0
	}

	public void CreateReward(CollectionDescription collection) { }

	public DescriptionModel<LocationCollectionTableDescription> get_DescriptionModel() { }

	public CollectionTableDestroyModel get_DestroyModel() { }

	public GatherSettlementCollectionsModel get_GatherSettlementCollectionsModel() { }

	public CollectionTableInitializeModel get_InitializeModel() { }

	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	public CollectionTableRewardModel get_RewardModel() { }

	public IReadOnlyDictionary<CollectionTableSlotDescription, CollectionTableSlotModel> get_SlotModels() { }

	public IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, IPrimitiveModel`1<Boolean>> get_UpgradeSlots() { }

	public bool IsRewardEmpty() { }

}

