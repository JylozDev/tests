namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingProgressViewUpdater : UpdaterPoolItem, IUpdater
{
	private const float _exp = 0,001; //Field offset: 0x0
	private MoneyLaunderingConversionView _view; //Field offset: 0x20
	private IMoneyWorkbenchModel _moneyWorkbenchModel; //Field offset: 0x28
	private PlotModel _plotModel; //Field offset: 0x30
	private long _period; //Field offset: 0x38
	private INow _now; //Field offset: 0x40
	private float _progress; //Field offset: 0x48
	private int _lastSeconds; //Field offset: 0x4C
	private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x50

	public MoneyLaunderingProgressViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyLaunderingProgressViewUpdater Init(MoneyLaunderingConversionView view, IMoneyWorkbenchModel moneyWorkbenchModel, PlotModel plotModel, ISetNow now, long period, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel) { }

	protected virtual void OnUpdate() { }

	private void UpdateStepProgress(float progress) { }

	private void UpdateTimeLabel(long remainingTimeMs) { }

}

