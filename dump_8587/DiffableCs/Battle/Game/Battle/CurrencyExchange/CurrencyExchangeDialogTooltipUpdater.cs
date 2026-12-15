namespace Game.Battle.CurrencyExchange;

public class CurrencyExchangeDialogTooltipUpdater : IUpdater
{
	private readonly InputModel _tooltipInputModel; //Field offset: 0x10
	private readonly TooltipMiniModel _tooltipMiniModel; //Field offset: 0x18
	private readonly RectTransform _tooltipTransform; //Field offset: 0x20
	private readonly TooltipPositionSettings _tooltipPositionSettings; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x58
	private readonly INow _now; //Field offset: 0x60
	private readonly CurrencyExchangeKeys _localizationKeys; //Field offset: 0x68
	private bool _isOpenedByCurrentDialog; //Field offset: 0x70
	private int _buyRemaining; //Field offset: 0x74
	private int _sellRemaining; //Field offset: 0x78
	private TooltipMiniContext _cachedContext; //Field offset: 0x80

	public CurrencyExchangeDialogTooltipUpdater(GlobalModel globalModel, BattleModel battleModel, InputModel tooltipTooltipInputModel, INow now, CurrencyExchangeDialogView dialogView, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private TooltipMiniContext BuildContext(int buyLimit, int buyRemaining, int sellLimit, int sellRemaining) { }

	private void Close() { }

	private TooltipMiniContext GetContext() { }

	private void Open() { }

	public override void Update() { }

}

