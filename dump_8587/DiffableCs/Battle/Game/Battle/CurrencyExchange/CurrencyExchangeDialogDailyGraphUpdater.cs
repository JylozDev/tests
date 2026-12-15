namespace Game.Battle.CurrencyExchange;

public class CurrencyExchangeDialogDailyGraphUpdater : IUpdater
{
	private const int _verticalMaxValue = 1600000; //Field offset: 0x0
	private const int _verticalSegments = 6; //Field offset: 0x0
	private const long _verticalInterval = 266666; //Field offset: 0x0
	private const long _horizontalInterval = 3600000; //Field offset: 0x0
	private const long _horizontalLabelInterval = 14400000; //Field offset: 0x0
	private readonly CurrencyExchangeDialogModel _dialogModel; //Field offset: 0x10
	private readonly UiGraphView _graphView; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly List<Point> _points; //Field offset: 0x28
	private readonly List<AxisLabel> _labels; //Field offset: 0x30
	private readonly IUpdater _updater; //Field offset: 0x38
	private bool _isActive; //Field offset: 0x40
	private bool _isBuying; //Field offset: 0x41
	private int _ratesCount; //Field offset: 0x44
	private long _gridStartTs; //Field offset: 0x48
	private long _gridEndTs; //Field offset: 0x50

	public CurrencyExchangeDialogDailyGraphUpdater(CurrencyExchangeDialogModel dialogModel, CurrencyExchangeDialogView dialogView, INow now) { }

	public override void Update() { }

	private void UpdateRates(bool isBuying) { }

}

