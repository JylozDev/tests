namespace Game.Realm.Sectors;

public class RealmDottedLineViewUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly TierViewDescriptions _tierViewDescriptions; //Field offset: 0x18
	private readonly RealmDottedLineView _view; //Field offset: 0x20
	private readonly SectorDescription _sectorDescription1; //Field offset: 0x28
	private readonly SectorDescription _sectorDescription2; //Field offset: 0x30

	public RealmDottedLineViewUpdater(RealmModel realmModel, TierViewDescriptions tierViewDescriptions, RealmDottedLineView view) { }

	public override void Update() { }

}

