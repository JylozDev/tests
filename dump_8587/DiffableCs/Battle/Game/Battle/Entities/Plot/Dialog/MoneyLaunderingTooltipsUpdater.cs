namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingTooltipsUpdater : UpdaterPoolItem, IUpdater
{
	private static readonly float _launderingTicksPerHour; //Field offset: 0x0
	private static readonly int _speedByResidence; //Field offset: 0x4
	private InputModel _inputModel; //Field offset: 0x20
	private TooltipMiniModel _tooltipMiniModel; //Field offset: 0x28
	private RectTransform _tooltipContainer; //Field offset: 0x30
	private TooltipPositionSettings _tooltipPositionSettings; //Field offset: 0x38
	private IMoneyWorkbenchModel _moneyWorkbenchModel; //Field offset: 0x68
	private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x70
	private PlotModel _plotModel; //Field offset: 0x78
	private INow _now; //Field offset: 0x80
	private ExchangeMoneyLocalization _localization; //Field offset: 0x88
	private bool _isOpenedByUs; //Field offset: 0x90
	private TooltipMiniContext _cachedContext; //Field offset: 0x98
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modules", "protect", "amount", "vip", "total", "limit", "dirtyAmount"})]
	private ValueTuple<Int32, Int32, Int32, Int32, Int32, Int32, Int32> _cacheKey; //Field offset: 0xA0

	private static MoneyLaunderingTooltipsUpdater() { }

	public MoneyLaunderingTooltipsUpdater() { }

	private TooltipMiniContext BuildContext(int speedByModules, int speedByProtect, int speedByAmount, int speedByVip, int speedTotal, int limit, int cashAmount) { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private TooltipMiniContext GetContext() { }

	private int GetIndexOfActiveBonus(int cashAmount, MoneyWorkbenchBonusEntry[] bonusDescriptions) { }

	public MoneyLaunderingTooltipsUpdater Init(MoneyLaunderingDialogModel model, IMoneyWorkbenchModel moneyWorkbenchModel, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, PlotModel plotModel, GlobalModel globalModel, INow now, RectTransform tooltipContainer, ExchangeMoneyLocalization exchangeMoneyLocalization) { }

	protected virtual void OnUpdate() { }

}

