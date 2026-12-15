namespace Game.Battle.CurrencyExchange;

public class CurrencyExchangeDialogGraphTooltipUpdater : IUpdater
{
	private readonly CurrencyExchangeDialogModel _dialogModel; //Field offset: 0x10
	private readonly UiGraphView _graphView; //Field offset: 0x18
	private readonly UiGraphTooltipView _tooltipView; //Field offset: 0x20
	private readonly List<Point> _points; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30
	private bool _isBuying; //Field offset: 0x31
	private int _hoverIndex; //Field offset: 0x34

	public CurrencyExchangeDialogGraphTooltipUpdater(CurrencyExchangeDialogModel dialogModel, UiGraphView graphView, List<Point> points) { }

	private bool TryGetHoverPoint(out Vector2 position, out int hoverIndex) { }

	public override void Update() { }

}

