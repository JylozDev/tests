namespace Models.Models.ClanBattleSpawnPoints;

public class ClanBattleSpawnPointsModel
{
	private readonly LocationDescription _locationDescription; //Field offset: 0x10
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x18
	private readonly ClanBattleSpawnPointModel _attackerSpawnPointModel; //Field offset: 0x20
	private readonly ClanBattleSpawnPointModel _defenderSpawnPointModel; //Field offset: 0x28

	public ClanBattleSpawnPointsModel(LocationDescription locationDescription, ClanBattleModel clanBattleModel) { }

	public LocationEnterPoint GetAttackerPoint() { }

	public LocationEnterPoint GetDefenderPoint() { }

}

