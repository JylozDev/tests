namespace Game.Battle.EntityModel.BattleCharacter.Crouch;

public class CharacterCrouchAnimationUpdater : IUpdater
{
	private readonly CharacterCrouchModel _crouch; //Field offset: 0x10
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18

	public CharacterCrouchAnimationUpdater(CharacterCrouchModel crouch, CharacterAnimationView animationView) { }

	public override void Update() { }

}

