namespace Game.Realm.ConquestSector.Updater;

public class ConquestSectorDialogModelUpdater : IUpdater
{
	private readonly ConquestSectorDialogModel _model; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly RealmVersion _realmVersion; //Field offset: 0x28
	private readonly ClanBattleBetModel _betModel; //Field offset: 0x30

	public ConquestSectorDialogModelUpdater(ConquestSectorDialogModel model, ClanModel clanModel, INow now, RealmVersion realmVersion) { }

	private bool GetAvailableByNeighbours() { }

	private bool HasAnyBet() { }

	public override void Update() { }

}

