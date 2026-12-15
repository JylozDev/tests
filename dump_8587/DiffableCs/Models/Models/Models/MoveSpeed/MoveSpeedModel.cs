namespace Models.Models.MoveSpeed;

public class MoveSpeedModel
{
	private readonly CharacterSpeedModel _characterSpeedModel; //Field offset: 0x10
	private readonly IPrimitiveModel<Boolean> _isSprintingModel; //Field offset: 0x18
	private readonly AimingModel _aimingModel; //Field offset: 0x20
	private readonly IMoveDirectionModel _moveDirectionModel; //Field offset: 0x28
	private readonly CrouchModel _crouchModel; //Field offset: 0x30
	private readonly BattleCharacterConfig _config; //Field offset: 0x38
	private readonly IPrimitiveModel<Boolean> _cheatSprintEnabled; //Field offset: 0x40
	private readonly SurrenderStateModel _surrenderStateModel; //Field offset: 0x48
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState; //Field offset: 0x50

	public MoveSpeedModel(CharacterSpeedModel characterSpeedModel, IPrimitiveModel<Boolean> isSprintingModel, AimingModel aimingModel, IMoveDirectionModel moveDirectionModel, CrouchModel crouchModel, BattleCharacterConfig config, IPrimitiveModel<Boolean> cheatSprintEnabled, SurrenderStateModel surrenderStateModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState) { }

	public float GetSpeed() { }

}

