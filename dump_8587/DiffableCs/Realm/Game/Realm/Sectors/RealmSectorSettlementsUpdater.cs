namespace Game.Realm.Sectors;

public class RealmSectorSettlementsUpdater : IUpdater
{
	private readonly SectorDescription _sectorDescription; //Field offset: 0x10
	private readonly RealmCellsView _sectorView; //Field offset: 0x18
	private readonly RealmVersion _realmVersion; //Field offset: 0x20
	private bool _isUpdated; //Field offset: 0x24

	public RealmSectorSettlementsUpdater(SectorDescription sectorDescription, RealmCellsView sectorView, RealmVersion realmVersion) { }

	public override void Update() { }

}

