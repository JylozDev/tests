namespace Game.Battle;

public class QuickSlotButtonsVisibleUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly StateGroup _primaryActionGroup; //Field offset: 0x18
	private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x20
	private SelectedItemIconType _oldState; //Field offset: 0x28

	public QuickSlotButtonsVisibleUpdater(IBattleEntitiesModel battleEntitiesModel, TouchUiView touchUiView, InventoryItemViewDescriptions inventoryItemViewDescriptions) { }

	private SelectedItemIconType GetState() { }

	public override void Update() { }

}

