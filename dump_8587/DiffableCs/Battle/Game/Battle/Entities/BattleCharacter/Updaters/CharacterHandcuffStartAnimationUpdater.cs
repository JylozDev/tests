namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterHandcuffStartAnimationUpdater : IUpdater
{
	private readonly ArrestTargetModel _arrestModel; //Field offset: 0x10
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18
	private bool _isActive; //Field offset: 0x20

	public CharacterHandcuffStartAnimationUpdater(ArrestTargetModel arrestModel, CharacterAnimationView animationView) { }

	public override void Update() { }

}

