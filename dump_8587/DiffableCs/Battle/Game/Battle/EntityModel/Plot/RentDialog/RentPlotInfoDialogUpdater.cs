namespace Game.Battle.EntityModel.Plot.RentDialog;

public class RentPlotInfoDialogUpdater : IUpdater
{
	private readonly RentPlotInfoDialogView _dialogView; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly bool _hasRequiredItem; //Field offset: 0x30
	private readonly bool _isLocalMove; //Field offset: 0x31

	public RentPlotInfoDialogUpdater(GlobalModel globalModel, BattleModel battleModel, RentPlotInfoDialogView dialogView, IBattleEntitiesModel battleEntitiesModel, GlobalScreenContent globalScreenContent, PointerButtonsItemModel itemsForTooltipModel, InventoryItemViewDescriptions inventoryItemViewDescriptions) { }

	public override void Update() { }

}

