namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class OtherLookRotationModelUpdater : IUpdater
{
	private readonly CharacterRotationModel _rotationModel; //Field offset: 0x10

	public OtherLookRotationModelUpdater(CharacterRotationModel rotationModel) { }

	private Quaternion GetOtherLookRotation(in Quaternion interpolatedLookRotation) { }

	public override void Update() { }

}

