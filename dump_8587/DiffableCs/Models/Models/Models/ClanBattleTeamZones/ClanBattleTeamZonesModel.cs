namespace Models.Models.ClanBattleTeamZones;

public class ClanBattleTeamZonesModel
{
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x10
	private readonly LocationDescription _locationDescription; //Field offset: 0x18
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x20
	private readonly List<PhysicsBodyId> _bodyIds; //Field offset: 0x28

	public ClanBattleTeamZonesModel(ClanBattleModel clanBattleModel, LocationDescription locationDescription, PhysicsSceneModel physicsSceneModel) { }

	public void Block() { }

	public void Unblock() { }

}

