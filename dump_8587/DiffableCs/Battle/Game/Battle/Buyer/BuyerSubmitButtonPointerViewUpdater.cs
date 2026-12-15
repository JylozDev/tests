namespace Game.Battle.Buyer;

public class BuyerSubmitButtonPointerViewUpdater : UpdaterPoolItem, IUpdater
{
	private BuyerDialogUpdaterView _view; //Field offset: 0x20
	private TutorialModel _tutorialModel; //Field offset: 0x28
	private Nullable<Boolean> _isActive; //Field offset: 0x30

	public BuyerSubmitButtonPointerViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuyerSubmitButtonPointerViewUpdater Init(TutorialModel tutorialModel, BuyerDialogUpdaterView view) { }

	protected virtual void OnUpdate() { }

}

