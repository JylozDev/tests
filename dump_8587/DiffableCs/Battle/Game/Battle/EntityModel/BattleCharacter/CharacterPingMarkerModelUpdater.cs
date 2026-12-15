namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterPingMarkerModelUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly PingMarkerCollidersModel _pingMarkerCollidersModel; //Field offset: 0x18
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x20
	private readonly ClanModel _clanModel; //Field offset: 0x28
	private readonly CapsuleCollider _collider; //Field offset: 0x30
	private readonly PartyModel _partyModel; //Field offset: 0x38
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x40
	private readonly ClientCharacterSlotsModel _characterSlotsModel; //Field offset: 0x48
	private PingMarkTypeDescription _result; //Field offset: 0x50
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x58

	public CharacterPingMarkerModelUpdater(BattleModel battleModel, IRegisterDisposable registerDisposable, CapsuleCollider collider, BattleCharacterModel battleCharacterModel, GlobalModel globalModel) { }

	private void Dispose() { }

	public override void Update() { }

}

