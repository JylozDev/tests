namespace Game.Realm.Map.HomeMarker;

public class RealmSectorMarkerUpdater : IUpdater
{
	private readonly SectorDescription _sectorDescription; //Field offset: 0x10
	private readonly RealmSectorMarkerView _view; //Field offset: 0x18
	private readonly RealmMapOwnershipChangesModel _realmMapOwnershipChangesModel; //Field offset: 0x20
	private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions; //Field offset: 0x28
	private readonly RealmDetailModel _detailModel; //Field offset: 0x30
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x38
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x40
	private bool _isDetailDistance; //Field offset: 0x48
	private bool _isInited; //Field offset: 0x49

	public RealmSectorMarkerUpdater(GlobalModel globalModel, RealmModel realmModel, SectorDescription sectorDescription, RealmSectorMarkerView view, bool isBurned, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

