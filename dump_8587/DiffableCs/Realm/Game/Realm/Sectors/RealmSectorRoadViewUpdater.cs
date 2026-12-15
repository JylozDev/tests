namespace Game.Realm.Sectors;

public class RealmSectorRoadViewUpdater : IUpdater
{
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x10
	private readonly RealmDetailModel _realmDetailModel; //Field offset: 0x18
	private readonly RealmSectorRoadView _view; //Field offset: 0x20
	private readonly SectorDescription _fromSectorDescription; //Field offset: 0x28
	private readonly SectorDescription _toSectorDescription; //Field offset: 0x30

	public RealmSectorRoadViewUpdater(RealmInfoModel realmInfoModel, RealmDetailModel realmDetailModel, RealmSectorRoadView view) { }

	public override void Update() { }

}

