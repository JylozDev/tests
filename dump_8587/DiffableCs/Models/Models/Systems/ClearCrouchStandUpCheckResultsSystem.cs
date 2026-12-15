namespace Models.Systems;

public class ClearCrouchStandUpCheckResultsSystem : IUpdateSystem
{
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x10

	public ClearCrouchStandUpCheckResultsSystem(CrouchStandUpModel crouchStandUpModel) { }

	public override void Update(ITick tick) { }

}

