namespace Models.Models.BattleCharacterStateModel;

public class BattleCharacterStateModel : IBattleCharacterStateModel
{
	private readonly IPrimitiveModel<Boolean> _isDeadModel; //Field offset: 0x10
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x18
	private readonly ICharacterHiddenStateModel _characterHiddenStateModel; //Field offset: 0x20
	private readonly ArrestTargetModel _arrestTargetModel; //Field offset: 0x28
	private readonly KnockoutModel _knockoutModel; //Field offset: 0x30
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState; //Field offset: 0x38

	public override BattleCharacterState Value
	{
		 get { } //Length: 881
	}

	public BattleCharacterStateModel(IPrimitiveModel<Boolean> isDeadModel, InVehicleModel inVehicleModel, ICharacterHiddenStateModel characterHiddenStateModel, ArrestTargetModel arrestTargetModel, KnockoutModel knockoutModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState) { }

	public override BattleCharacterState get_Value() { }

}

