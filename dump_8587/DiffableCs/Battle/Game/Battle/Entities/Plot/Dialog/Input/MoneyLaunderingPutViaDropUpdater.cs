namespace Game.Battle.Entities.Plot.Dialog.Input;

public class MoneyLaunderingPutViaDropUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDragAndDropModel _inventoryDragAndDropModel; //Field offset: 0x20
	private ClientMoneyWorkbenchModel _clientWorkbenchModel; //Field offset: 0x28
	private DropAreaView _dropArea; //Field offset: 0x30
	private int _modelEntityId; //Field offset: 0x38
	private ItemMoveModel _itemMoveModel; //Field offset: 0x40
	private PersonalNotificationModel _notification; //Field offset: 0x48
	private ExchangeMoneyLocalization _localization; //Field offset: 0x50

	public MoneyLaunderingPutViaDropUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyLaunderingPutViaDropUpdater Init(int modelModelEntityId, InventoryDragAndDropModel inventoryDragAndDropModel, ClientMoneyWorkbenchModel clientWorkbenchModel, DropAreaView dropArea, ItemMoveModel itemMoveModel, PersonalNotificationModel notification, ExchangeMoneyLocalization localization) { }

	protected virtual void OnUpdate() { }

}

