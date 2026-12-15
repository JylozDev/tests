namespace Game.Battle.Buyer;

public class BuyerDialogModelUpdater : UpdaterPoolItem, IUpdater
{
	private IDataModel _buyerInventoryDataModel; //Field offset: 0x20
	private BuyerDialogModel _buyerDialogModel; //Field offset: 0x28
	private long _dataTickIndex; //Field offset: 0x30

	public BuyerDialogModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuyerDialogModelUpdater Init(IDataModel buyerInventoryDataModel, BuyerDialogModel buyerDialogModel) { }

	protected virtual void OnUpdate() { }

}

