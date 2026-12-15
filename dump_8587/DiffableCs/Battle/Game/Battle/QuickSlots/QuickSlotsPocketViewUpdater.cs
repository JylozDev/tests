namespace Game.Battle.QuickSlots;

public class QuickSlotsPocketViewUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public QuickSlotsPocketViewUpdater(BattleModel battleModel, IReadOnlyList<ItemQuickSlotPocketView> stackableSlotViews, PlayerClientModel clientModel, BattleCharacterModel serverModel, UpdaterPool updaterPool, GlobalScreenContent globalScreenContent, INow now, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

