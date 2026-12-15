namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterStateAnimationUpdater : IUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly StateAnimationModel _stateAnimationModel; //Field offset: 0x18
	private State _state; //Field offset: 0x20

	public CharacterStateAnimationUpdater(CharacterAnimationView animationView, StateAnimationModel stateAnimationModel) { }

	public override void Update() { }

}

