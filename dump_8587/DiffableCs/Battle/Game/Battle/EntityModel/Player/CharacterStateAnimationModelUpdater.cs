namespace Game.Battle.EntityModel.Player;

public class CharacterStateAnimationModelUpdater : IUpdater
{
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState; //Field offset: 0x10
	private readonly ICharacterHiddenStateModel _hiddenStateModel; //Field offset: 0x18
	private readonly StateAnimationModel _stateAnimationModel; //Field offset: 0x20
	private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationConfig; //Field offset: 0x28
	private readonly BattleCharacterAnimatorModel _animatorModel; //Field offset: 0x30
	private readonly IHitBoxAccessModel _hitBoxAccessModel; //Field offset: 0x38
	private readonly BattleModeDescription _battleModeDescription; //Field offset: 0x40
	private readonly IPrimitiveModel<Int64> _timeFalling; //Field offset: 0x48
	private readonly HashSet<BattleCharacterAnimatorStateDescription> _fallingGroup; //Field offset: 0x50
	private readonly HashSet<BattleCharacterAnimatorStateDescription> _swimmingGroup; //Field offset: 0x58
	private readonly HashSet<BattleCharacterAnimatorStateDescription> _jumpingGroup; //Field offset: 0x60
	private CharacterControllerStateDescription _oldState; //Field offset: 0x68

	public CharacterStateAnimationModelUpdater(IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, ICharacterHiddenStateModel hiddenStateModel, StateAnimationModel stateAnimationModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationConfig, BattleCharacterAnimatorModel animatorModel, IHitBoxAccessModel hitBoxAccessModel, BattleModeDescription battleModeDescription, IPrimitiveModel<Int64> timeFalling) { }

	private State GetAnimatorState() { }

	private State GetControllerState() { }

	public override void Update() { }

}

