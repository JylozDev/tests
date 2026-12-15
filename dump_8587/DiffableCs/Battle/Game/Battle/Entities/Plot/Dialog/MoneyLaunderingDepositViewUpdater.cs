namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingDepositViewUpdater : UpdaterPoolItem, IUpdater
{
	private const int CurrencyLetterLength = 1; //Field offset: 0x0
	private MoneyLaunderingDepositView _view; //Field offset: 0x20
	private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x28
	private int _previousValue; //Field offset: 0x30
	private string _previousText; //Field offset: 0x38

	public MoneyLaunderingDepositViewUpdater() { }

	private void ClampCaretPosition() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyLaunderingDepositViewUpdater Init(MoneyLaunderingDepositView view, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel) { }

	protected virtual void OnUpdate() { }

	private char OnValidateInput(string text, int charindex, char addedChar) { }

	private void ParseInputFieldValue(int maxValue) { }

	private void SetValue(int value) { }

	private void SetValueClampMax(int value, int maxValue) { }

}

