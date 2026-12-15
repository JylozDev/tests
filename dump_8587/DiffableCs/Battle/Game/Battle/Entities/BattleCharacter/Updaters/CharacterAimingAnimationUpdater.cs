namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterAimingAnimationUpdater : IUpdater
{
	private readonly CharacterAimingModel _aimingModel; //Field offset: 0x10
	private readonly CharacterAnimationView _view; //Field offset: 0x18

	public CharacterAimingAnimationUpdater(CharacterAimingModel aimingModel, CharacterAnimationView view) { }

	public override void Update() { }

}

