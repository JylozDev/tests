namespace Game.Battle.Entities.BattleCharacter.Animations;

public class SelectAnimationControllerUpdater : IUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly CharacterFootstepsEventView _footstepsEventView; //Field offset: 0x18
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x20
	private readonly AnimatorControllersPool _animatorControllersPool; //Field offset: 0x28
	private readonly AnimatorOverrideController _unarmedOverrideController; //Field offset: 0x30
	private BattleCharacterAnimatorLayerDescription _currentState; //Field offset: 0x38

	public SelectAnimationControllerUpdater(CharacterAnimationView animationView, CharacterFootstepsEventView footstepsEventView, BattleCharacterModel battleCharacterModel, AnimatorControllersPool animatorControllersPool, AnimatorOverrideController unarmedOverrideController) { }

	private static int GetFootstepMovementSet(BattleCharacterAnimatorLayerDescription state) { }

	private int GetKeepStateLayersMask(BattleCharacterAnimatorLayerDescription state) { }

	private BattleCharacterAnimatorLayerDescription GetState() { }

	private bool HasStartStopMovement(BattleCharacterAnimatorLayerDescription state) { }

	private static bool IsCargo(BattleCharacterAnimatorLayerDescription state) { }

	private bool StartsCargoLift(BattleCharacterAnimatorLayerDescription state) { }

	public override void Update() { }

	private void UpdateState() { }

}

