namespace Game.Battle.EntityModel.Player;

public class TeleportRotationUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x18
	private PlayerEntityModel _player; //Field offset: 0x20
	private CharacterRotationModel _rotationModel; //Field offset: 0x28
	private ITransformModel _transform; //Field offset: 0x30
	private IPrimitiveModel<Int64> _teleportTs; //Field offset: 0x38
	private DesiredYawModel _desiredYawModel; //Field offset: 0x40
	private DesiredYawModel _desiredYawServerModel; //Field offset: 0x48
	private LookDirectionModel _lookDirection; //Field offset: 0x50
	private IBattleCharacterStateModel _stateModel; //Field offset: 0x58
	private long _lastTeleportTs; //Field offset: 0x60
	private BattleCharacterState _lastCharacterState; //Field offset: 0x68

	public TeleportRotationUpdater(IBattleEntitiesModel battleEntitiesModel, PlayerRotationInputModel playerRotationInput) { }

	private void InitPlayerUpdaters() { }

	public override void Update() { }

}

