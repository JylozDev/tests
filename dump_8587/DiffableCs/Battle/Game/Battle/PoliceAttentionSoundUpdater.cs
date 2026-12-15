namespace Game.Battle;

public class PoliceAttentionSoundUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly IPrimitiveModel<PlayerRoleDescription> _roleModel; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _attentionSound; //Field offset: 0x28
	private int _wantedPoints; //Field offset: 0x30
	private float _starTime; //Field offset: 0x34

	public PoliceAttentionSoundUpdater(IBattleEntitiesModel battleEntitiesModel, IPrimitiveModel<PlayerRoleDescription> roleModel, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription) { }

	public override void Update() { }

}

