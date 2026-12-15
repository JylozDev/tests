namespace Models.Models.CharacterValidation;

public class CharacterValidationModel
{
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x10
	private readonly KnockdownModel _knockdownModel; //Field offset: 0x18
	private readonly RevivalModel _revivalModel; //Field offset: 0x20
	private readonly KnockoutModel _knockoutModel; //Field offset: 0x28

	public CharacterValidationModel(IBattleCharacterStateModel stateModel, KnockdownModel knockdownModel, RevivalModel revivalModel, KnockoutModel knockoutModel) { }

	private bool CanPerformActions() { }

	public bool CanPerformHiddenActions() { }

	public bool CanPerformIdleActions() { }

	public bool CanPerformInVehicleActions() { }

	public bool CanPerformKnockoutActions(long now) { }

	public bool CanPerformSwimmingActions() { }

}

