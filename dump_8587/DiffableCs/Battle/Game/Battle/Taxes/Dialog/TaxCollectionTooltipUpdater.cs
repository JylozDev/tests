namespace Game.Battle.Taxes.Dialog;

public class TaxCollectionTooltipUpdater : IUpdater
{
	private readonly TaxCollectionDialogView _dialogView; //Field offset: 0x10
	private readonly TooltipMiniModel _tooltipMiniModel; //Field offset: 0x18
	private readonly TaxKeys _taxKeys; //Field offset: 0x20
	private readonly TooltipPositionSettings _tooltipPositionSettings; //Field offset: 0x28
	private readonly TooltipMiniContext _toolTipContext; //Field offset: 0x58
	private bool _isOpenedByUs; //Field offset: 0x60

	public TaxCollectionTooltipUpdater(TaxCollectionDialogView dialogView, TooltipMiniModel tooltipMiniModel, TaxKeys taxKeys, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	public override void Update() { }

}

