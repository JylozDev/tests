namespace Game.Battle.EntityModel.Player;

public class PlayerReceiveDamageUpdater : IUpdater
{
	private readonly IPrimitiveModel<PlayerRoleDescription> _roleModel; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly ReceivedDamageModel _receivedDamageModel; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private readonly BattleCharacterViewDescription _battleCharacterViewDescription; //Field offset: 0x38

	public PlayerReceiveDamageUpdater(IPrimitiveModel<PlayerRoleDescription> roleModel, IBattleCharacterStateModel stateModel, ReceivedDamageModel receivedDamageModel, TimeModel time, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription) { }

	public override void Update() { }

}

