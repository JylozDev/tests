namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingTakeDepositButtonActivityUpdater : UpdaterPoolItem, IUpdater
{
	private IMoneyWorkbenchModel _model; //Field offset: 0x20
	private CompositeButtonView _takeDepositButtonView; //Field offset: 0x28
	private Slider _depositSlider; //Field offset: 0x30
	private CompositeButtonView _conversionStartButtonView; //Field offset: 0x38
	private CompositeButtonView _conversionStopButtonView; //Field offset: 0x40

	public MoneyLaunderingTakeDepositButtonActivityUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyLaunderingTakeDepositButtonActivityUpdater Init(IMoneyWorkbenchModel model, MoneyLaunderingDialogView view) { }

	protected virtual void OnUpdate() { }

}

