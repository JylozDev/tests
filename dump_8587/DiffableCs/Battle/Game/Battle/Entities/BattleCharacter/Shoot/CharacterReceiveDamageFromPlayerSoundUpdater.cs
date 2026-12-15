namespace Game.Battle.Entities.BattleCharacter.Shoot;

public class CharacterReceiveDamageFromPlayerSoundUpdater : IUpdater
{
	private readonly CharacterReceiveDamageFromPlayerModel _receiveDamageFromPlayerModel; //Field offset: 0x10
	private readonly GameObject _soundEmitter; //Field offset: 0x18
	private readonly Event _extendBattleMode; //Field offset: 0x20
	private readonly IPrimitiveModel<PlayerRoleDescription> _serverModelRole; //Field offset: 0x28
	private long _lastIndex; //Field offset: 0x30

	public CharacterReceiveDamageFromPlayerSoundUpdater(CharacterReceiveDamageFromPlayerModel receiveDamageFromPlayerModel, GameObject soundEmitter, Event extendBattleMode, IPrimitiveModel<PlayerRoleDescription> serverModelRole) { }

	public override void Update() { }

}

