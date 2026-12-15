namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "crouchModel", "crouchRequest", "crouchIntention", "sprintModel", "character"})]
public class CrouchSystem : System<ValueTuple`6<Int32, CrouchModel, RequestModel`1<CrouchInputDescription>, IntentionModel, SprintModel, CharacterControllerModel>>
{
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x38
	private readonly CrouchSitDownModel _crouchSitDownModel; //Field offset: 0x40

	public CrouchSystem(CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel) { }

	private bool CheckCrouch(SprintModel sprintModel) { }

	private void SitDown(CrouchModel crouchModel, long now, CharacterControllerModel character) { }

	private void StandUp(int id, CrouchModel crouchModel, long now, CharacterControllerModel character) { }

	protected virtual void Tick(ITick tick) { }

}

