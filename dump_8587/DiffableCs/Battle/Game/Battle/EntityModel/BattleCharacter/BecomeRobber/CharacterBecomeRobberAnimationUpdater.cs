namespace Game.Battle.EntityModel.BattleCharacter.BecomeRobber;

public class CharacterBecomeRobberAnimationUpdater : IUpdater
{
	private enum PutMaskAnimPhase : int
	{
		None = 0,
		PreCast = 1,
		Cast = 2,
		PostCast = 3,
	}

	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly BecomeRobberModel _becomeRobberModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly SkeletonAnimationModel _skeletonAnimationModel; //Field offset: 0x28
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x30
	private bool _isActive; //Field offset: 0x38

	public CharacterBecomeRobberAnimationUpdater(CharacterAnimationView animationView, BecomeRobberModel becomeRobberModel, INow now, SkeletonAnimationModel skeletonAnimationModel, IBattleCharacterStateModel stateModel) { }

	private ValueTuple<PutMaskAnimPhase, Single> GetParams() { }

	public override void Update() { }

}

