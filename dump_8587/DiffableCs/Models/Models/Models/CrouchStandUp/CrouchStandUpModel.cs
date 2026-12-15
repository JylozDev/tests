namespace Models.Models.CrouchStandUp;

public class CrouchStandUpModel
{
	private const float _castLengthEps = 0,001; //Field offset: 0x0
	private const float _castRadiusEps = 0,01; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly SphereCastModel _sphereCastModel; //Field offset: 0x18
	private readonly Dictionary<Int32, Boolean> _results; //Field offset: 0x20

	public CrouchStandUpModel(PhysicsSceneModel physicsSceneModel, SphereCastModel sphereCastModel) { }

	private ValueTuple<Single, Single> CalculateCastParams(PhysicsCharacterConfig config, float capsuleLength, float capsuleRadius) { }

	public bool CheckFreeSpaceToStandUp(int id, CharacterControllerModel character) { }

	public void Clear() { }

	public bool IsCrouching(CrouchModel crouchModel) { }

	private bool IsFreeSpaceAbove(CharacterControllerModel character) { }

}

