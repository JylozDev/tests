namespace Game.Battle.UiUpdater;

public class BattleTooltipViewUpdater : BaseTooltipViewUpdater
{
	private CargoTooltipContextAdapter _cargoContextAdapter; //Field offset: 0x60
	private InventoryTooltipContextAdapter _inventoryContextAdapter; //Field offset: 0x68
	private BattleSimpleInventoryTooltipContextAdapter _battleSimpleInventoryContextAdapter; //Field offset: 0x70
	private CarTooltipContextAdapter _carTooltipContextAdapter; //Field offset: 0x78
	private HelicopterTooltipContextAdapter _helicopterTooltipContextAdapter; //Field offset: 0x80
	private VendorTreeTooltipContextAdapter _vendorTreeTooltipContextAdapter; //Field offset: 0x88
	private VendorTreeImprisonmentLockedNodeTooltipContextAdapter _vendorTreeImprisonmentLockedNodeTooltipContextAdapter; //Field offset: 0x90
	private SimpleTooltipContextAdapter _simpleContextAdapter; //Field offset: 0x98
	private ITooltipContextAdapter _adapter; //Field offset: 0xA0

	public BattleTooltipViewUpdater() { }

	protected virtual void Dispose() { }

	public BattleTooltipViewUpdater Init(GlobalModel globalModel, BattleModel battleModel, ItemTooltipView tooltipView, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, TooltipModel tooltipModel, InputAction splitInputAction, IRegisterDisposable registerDisposable, CurrentInventoryModel currentInventoryModel = null) { }

	protected virtual void OnUpdate() { }

}

