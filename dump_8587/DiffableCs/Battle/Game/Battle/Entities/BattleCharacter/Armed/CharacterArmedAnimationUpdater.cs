namespace Game.Battle.Entities.BattleCharacter.Armed;

public class CharacterArmedAnimationUpdater : IUpdater
{
	private readonly ArmedModel _armedModel; //Field offset: 0x10
	private readonly CharacterArmedModel _characterArmedModel; //Field offset: 0x18
	private readonly CharacterAnimationView _animationView; //Field offset: 0x20
	private bool _isArmed; //Field offset: 0x28

	public CharacterArmedAnimationUpdater(ArmedModel armedModel, CharacterArmedModel characterArmedModel, CharacterAnimationView animationView) { }

	public override void Update() { }

}

