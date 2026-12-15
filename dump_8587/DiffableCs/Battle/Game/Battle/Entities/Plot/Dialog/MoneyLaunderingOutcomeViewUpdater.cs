namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingOutcomeViewUpdater : UpdaterPoolItem, IUpdater
{
	private MoneyLaunderingOutcomeView _view; //Field offset: 0x20
	private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x28
	private TutorialModel _tutorialModel; //Field offset: 0x30

	public MoneyLaunderingOutcomeViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyLaunderingOutcomeViewUpdater Init(MoneyLaunderingOutcomeView view, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, TutorialModel tutorialModel) { }

	protected virtual void OnUpdate() { }

}

