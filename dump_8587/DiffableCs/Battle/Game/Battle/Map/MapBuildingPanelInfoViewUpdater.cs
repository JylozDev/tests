namespace Game.Battle.Map;

public class MapBuildingPanelInfoViewUpdater : IUpdater
{
	private const int _wideSize = 2; //Field offset: 0x0
	private const int _narrowSize = 1; //Field offset: 0x0
	private readonly MapObjectInfoPanelView _view; //Field offset: 0x10
	private readonly MapDialogModel _mapDialogModel; //Field offset: 0x18
	private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x20
	private readonly PooledLoadedComponentContent<MapObjectInfoRewardItemView> _itemTemplate; //Field offset: 0x28
	private readonly PointerButtonsItemModel _openTooltipButtonsModel; //Field offset: 0x30
	private readonly PointerButtonsCargoModel _pointerButtonsCargoModel; //Field offset: 0x38
	private readonly BattleModel _battleModel; //Field offset: 0x40
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x48
	private readonly PartyModel _partyModel; //Field offset: 0x50
	private readonly ClanModel _clanModel; //Field offset: 0x58
	private readonly InventoryScreenContent _inventoryScreenContent; //Field offset: 0x60
	private readonly GatherSettlementCollectionsModel _gatherSettlementCollectionsModel; //Field offset: 0x68
	private readonly List<IDisposableContent`1<MapObjectInfoRewardItemView>> _shownItems; //Field offset: 0x70
	private readonly List<IDisposable> _disposables; //Field offset: 0x78
	private IMapMarkerModel _oldMapInfoDescription; //Field offset: 0x80
	private readonly MapMarkerViewDescriptions _mapMarkerViewDescriptions; //Field offset: 0x88

	public MapBuildingPanelInfoViewUpdater(MapObjectInfoPanelView view, MapDialogModel mapDialogModel, PooledLoadedComponentContent<MapObjectInfoRewardItemView> itemTemplate, PointerButtonsItemModel openTooltipButtonsModel, PointerButtonsCargoModel pointerButtonsCargoModel, BattleModel battleModel, GlobalModel globalModel, InventoryScreenContent inventoryScreenContent, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__18_0() { }

	private void ClearCachedBuildingInfo() { }

	private bool IsOwnerKnown(long ownerPublicId) { }

	private void ProcessActivity(LocationActivity activity) { }

	private void SetupBuildingCommonInfo(MapBuildingDescription mapViewDescription) { }

	private void SetupBuildingOwnershipInfo(IBuildingMapMarkerModel buildingMapMarkerModel) { }

	private void SetupMarkerInfo(IMapMarkerModel infoMapMarkerModel) { }

	public override void Update() { }

	private void UpdateRewards(MapBuildingDescription mapViewDescription) { }

}

