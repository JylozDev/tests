namespace Game.Battle.Inventory.Progress;

public class InventoryProgressQuickSlotUpdater : IUpdater
{
	private enum QuickSlotUseState : int
	{
		UsingFromQuickSlot = 0,
		SwitchToTargetSlot = 1,
		Using = 2,
	}

	private readonly INow _now; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18

	public InventoryProgressQuickSlotUpdater(INow now, IBattleEntitiesModel battleEntitiesModel) { }

	private static QuickSlotUseState GetQuickSlotState(BattleCharacterModel characterModel) { }

	private static long SwitchToTargetSlotProgress(BattleCharacterModel characterModel, long now, long firstStep) { }

	public override void Update() { }

	private void UpdateProgress(PlayerEntityModel player) { }

	private static void UpdateSource(PlayerEntityModel player) { }

	private static void UpdateTarget(PlayerEntityModel player) { }

	private static long UsingItemProgress(BattleCharacterModel characterModel, long now, long firstStep, long castDuration, long postCastDuration) { }

}

