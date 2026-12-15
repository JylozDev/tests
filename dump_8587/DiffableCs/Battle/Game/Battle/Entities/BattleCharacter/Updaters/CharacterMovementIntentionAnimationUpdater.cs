namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterMovementIntentionAnimationUpdater : IUpdater
{
	private readonly IPrimitiveModel<Boolean> _hasMovementIntention; //Field offset: 0x10
	private readonly BecomeRobberModel _becomeRobberModel; //Field offset: 0x18
	private readonly CharacterAnimationView _characterAnimationView; //Field offset: 0x20
	private bool _isInitialized; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x29

	public CharacterMovementIntentionAnimationUpdater(IPrimitiveModel<Boolean> hasMovementIntention, BecomeRobberModel becomeRobberModel, CharacterAnimationView characterAnimationView) { }

	public override void Update() { }

}

