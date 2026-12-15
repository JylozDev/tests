namespace Models.Models.LootNodeReset;

public class LootNodeResetModel
{
	private static readonly UnlockStateDescription _lockedState; //Field offset: 0x0
	private readonly LootNodeStepsModel _steps; //Field offset: 0x10
	private readonly IPrimitiveModel<UnlockStateDescription> _unlockState; //Field offset: 0x18
	private readonly IPrimitiveModel<Boolean> _isEmpty; //Field offset: 0x20
	private readonly LocationLootNodeDescription _lootNodeDescription; //Field offset: 0x28

	private static LootNodeResetModel() { }

	public LootNodeResetModel(LootNodeStepsModel steps, IPrimitiveModel<UnlockStateDescription> unlockState, IPrimitiveModel<Boolean> isEmpty, LocationLootNodeDescription lootNodeDescription) { }

	private bool GetEmptyState(Random random) { }

	public void Reset(Random random) { }

}

