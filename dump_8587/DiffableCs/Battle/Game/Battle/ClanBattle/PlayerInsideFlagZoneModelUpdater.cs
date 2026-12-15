namespace Game.Battle.ClanBattle;

public class PlayerInsideFlagZoneModelUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly LocationDescription _location; //Field offset: 0x18
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x20
	private LocationClanBattleConquestObjectDescription _conquestObjectDescription; //Field offset: 0x28

	public PlayerInsideFlagZoneModelUpdater(IBattleEntitiesModel battleEntitiesModel, LocationDescription location, ClanBattleModel clanBattleModel) { }

	public override void Update() { }

}

