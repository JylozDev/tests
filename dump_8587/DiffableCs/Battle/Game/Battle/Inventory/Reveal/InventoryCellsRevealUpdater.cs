namespace Game.Battle.Inventory.Reveal;

public class InventoryCellsRevealUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private IRevealContainerModel _revealContainerModel; //Field offset: 0x28
	private InventoryRevealViewDescriptions _viewDescriptions; //Field offset: 0x30
	private GameObject _uiSoundObject; //Field offset: 0x38
	private bool _isActive; //Field offset: 0x40

	public InventoryCellsRevealUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryCellsRevealUpdater Init(IRevealContainerModel revealContainerModel, List<IInventoryItemMoveContext> moveContexts, ScrolledCellsUiView view, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

	private void StopSound() { }

}

