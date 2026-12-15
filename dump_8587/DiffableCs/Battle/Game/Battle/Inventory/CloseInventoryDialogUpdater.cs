namespace Game.Battle.Inventory;

public class CloseInventoryDialogUpdater : IUpdater
{
	private readonly IScreenModel _inventoryDialogModel; //Field offset: 0x10
	private readonly List<IScreenModel> _dialogs; //Field offset: 0x18
	private bool _isAnotherDialogActive; //Field offset: 0x20

	public CloseInventoryDialogUpdater(BattleModel battleModel, GlobalModel globalModel) { }

	private bool IsAnotherDialogActive() { }

	public override void Update() { }

}

