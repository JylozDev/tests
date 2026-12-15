namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class CharacterLookRotationViewUpdater : IUpdater
{
	private readonly CharacterRotationModel _rotationModel; //Field offset: 0x10
	private readonly Transform _transform; //Field offset: 0x18

	public CharacterLookRotationViewUpdater(Transform transform, CharacterRotationModel rotationModel) { }

	public override void Update() { }

}

