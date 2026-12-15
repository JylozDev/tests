namespace Game.Realm.Sectors;

public class RealmBuildingsSizeByZoomUpdater : IUpdater
{
	private readonly List<RealmBuildingsMarkerView> _buildings; //Field offset: 0x10
	private readonly RealmDetailModel _detailModel; //Field offset: 0x18
	private bool _isDetailDistance; //Field offset: 0x20

	public RealmBuildingsSizeByZoomUpdater(RealmDetailModel detailModel, List<RealmBuildingsMarkerView> buildings) { }

	public override void Update() { }

}

