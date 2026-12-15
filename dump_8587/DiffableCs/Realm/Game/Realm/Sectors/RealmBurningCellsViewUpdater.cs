namespace Game.Realm.Sectors;

public class RealmBurningCellsViewUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmBurnCellsView _view; //Field offset: 0x18
	private readonly TierViewDescriptions _tierViewDescriptions; //Field offset: 0x20
	private bool _isUpdated; //Field offset: 0x28
	private float _normalizedDistance; //Field offset: 0x2C

	public RealmBurningCellsViewUpdater(RealmModel realmModel, RealmBurnCellsView view, TierViewDescriptions tierViewDescriptions) { }

	public override void Update() { }

}

