namespace Game.Battle.CurrencyExchange;

public class CurrencyExchangeDialogViewUpdater : IUpdater
{
	private readonly CurrencyExchangeDialogModel _dialogModel; //Field offset: 0x10
	private readonly CurrencyExchangeDialogView _dialogView; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly CurrencyExchangeKeys _currencyExchangeKeys; //Field offset: 0x30
	private Nullable<Availability> _availabilityState; //Field offset: 0x38
	private Nullable<Int32> _hintAmount; //Field offset: 0x40

	public CurrencyExchangeDialogViewUpdater(BattleModel battleModel, CurrencyExchangeDialogView dialogView, INow now, BattleScreenContent battleScreenContent) { }

	private static void SetTimer(TextLabel<TimeSpan> timerText, long timerMs) { }

	public override void Update() { }

	private void UpdateAmountAvailability() { }

	private void UpdateAmountInputField() { }

	private void UpdateAvailableState(Availability availabilityState) { }

	private void UpdateBuyTab(Availability availabilityState) { }

	private void UpdateRate() { }

	private void UpdateSellTab(Availability availabilityState) { }

}

