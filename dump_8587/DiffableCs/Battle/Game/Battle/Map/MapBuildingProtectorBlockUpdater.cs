namespace Game.Battle.Map;

public class MapBuildingProtectorBlockUpdater : IUpdater
{
	private static readonly float _profitPeriodsPerHour; //Field offset: 0x0
	private readonly MapObjectInfoPanelView _view; //Field offset: 0x10
	private readonly MapDialogModel _mapDialogModel; //Field offset: 0x18
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x20
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x28
	private IBuildingMapMarkerModel _mapMarkerModel; //Field offset: 0x30

	private static MapBuildingProtectorBlockUpdater() { }

	public MapBuildingProtectorBlockUpdater(GlobalModel globalModel, MapObjectInfoPanelView view, MapDialogModel mapDialogModel) { }

	public override void Update() { }

}

