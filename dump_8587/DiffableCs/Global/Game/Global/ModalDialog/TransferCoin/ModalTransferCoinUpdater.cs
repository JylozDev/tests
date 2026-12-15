namespace Game.Global.ModalDialog.TransferCoin;

public class ModalTransferCoinUpdater : UpdaterPoolItem, IUpdater
{
	private ModalTransferCoinModel _model; //Field offset: 0x20
	private ModalTransferCoinView _view; //Field offset: 0x28

	public ModalTransferCoinUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ModalTransferCoinUpdater Init(ModalTransferCoinModel model, ModalTransferCoinView view) { }

	private bool IsInputStarted(int value, bool isFocused) { }

	protected virtual void OnUpdate() { }

}

