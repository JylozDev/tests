namespace Game.Battle.EntityModel.CollectionTable;

public class CollectionTableTargetActions
{
	private readonly int _id; //Field offset: 0x10
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x18
	private readonly ICollectionTableModel _collectionTableModel; //Field offset: 0x20
	private readonly GlobalModel _globalModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _localizationKeysUnavailableKeys; //Field offset: 0x38
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ITargetAction <Interact>k__BackingField; //Field offset: 0x48

	public ITargetAction Interact
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionTableTargetActions(ICollectionTableModel collectionTableModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalModel globalModel) { }

	[CompilerGenerated]
	private void <OpenInventory>g__ShowDialog|11_0() { }

	private bool CanInteract() { }

	[CompilerGenerated]
	public ITargetAction get_Interact() { }

	private void OpenBuilder() { }

	private void OpenInventory() { }

	private bool TryGetInvalidInteractNotification(out LocalizedString invalidNotification) { }

	private void UnavailableToInteract() { }

}

