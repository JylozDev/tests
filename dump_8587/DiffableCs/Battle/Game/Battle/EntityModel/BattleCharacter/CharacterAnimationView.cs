namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterAnimationView : MonoBehaviour, IComponentContent, IVelocityAnimationView
{
	internal enum ArrestedEnterState : int
	{
		Default = 0,
		FromKnockout = 1,
	}

	private struct LayerState
	{
		public int StateHash; //Field offset: 0x0
		public float NormalizedTime; //Field offset: 0x4
		public float Weight; //Field offset: 0x8

	}

	private struct Parameter
	{
		public float Float; //Field offset: 0x0
		public int Int; //Field offset: 0x4
		public bool Bool; //Field offset: 0x8

	}

	internal enum State : int
	{
		Grounded = 0,
		Falling = 1,
		FallingFromHeight = 2,
		Jumping = 3,
		Swimming = 4,
	}

	private enum StopAnimationType : int
	{
		None = 0,
		Movement = 1,
		HandsUp = 2,
	}

	[SerializeField]
	private Animator _animator; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CharacterHeadManualControlView <HeadManualControlView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CharacterTorsoDeformationView <CharacterTorsoDeformationView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <VelocityChangeSpeed>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <VelocityChangeAcceleration>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private float <VelocitySmoothTime>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private float <LayerChangeSpeed>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[SerializeField]
	private AnimationStateAssistant <AnimationStateAssistant>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private AnimatorEventView <AnimatorEventView>k__BackingField; //Field offset: 0x50
	[SerializeField]
	private float stopMoveThreshold; //Field offset: 0x58
	[SerializeField]
	private float _sprintTurnSpeedSmoothTime; //Field offset: 0x5C
	[SerializeField]
	private float _grenadeSwingSmoothTime; //Field offset: 0x60
	[Header("Phase Matching")]
	[SerializeField]
	private float _stopCrossfadeDuration; //Field offset: 0x64
	[Header("State Thresholds")]
	[SerializeField]
	private float _startStopThreshold; //Field offset: 0x68
	[Range(0, 180)]
	[SerializeField]
	private float _sprintTurnAngle; //Field offset: 0x6C
	[SerializeField]
	private float _startToIdleTransitionTime; //Field offset: 0x70
	[SerializeField]
	private float _startToStopTransitionTime; //Field offset: 0x74
	[SerializeField]
	private float _startToStopTransitionOffset; //Field offset: 0x78
	[CompilerGenerated]
	private bool <SupportsSprintTurn>k__BackingField; //Field offset: 0x7C
	private readonly Dictionary<Int32, Parameter> _copyOfParameters; //Field offset: 0x80
	private readonly List<LayerState> _copyOfLayerStates; //Field offset: 0x88
	private float _crossFadingToStopEndTs; //Field offset: 0x90

	public private AnimationStateAssistant AnimationStateAssistant
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Animator Animator
	{
		 get { } //Length: 5
	}

	public private AnimatorEventView AnimatorEventView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool CanCrossFadeToTurnAroundStop
	{
		 get { } //Length: 361
	}

	public private CharacterTorsoDeformationView CharacterTorsoDeformationView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CharacterHeadManualControlView HeadManualControlView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsStartStopMode
	{
		 get { } //Length: 111
	}

	public private float LayerChangeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public float SprintTurnAngle
	{
		 get { } //Length: 6
	}

	public float StartStopThreshold
	{
		 get { } //Length: 6
	}

	public float StopMoveThreshold
	{
		 get { } //Length: 6
	}

	public private bool SupportsSprintTurn
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override float VelocityChangeAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override float VelocityChangeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override float VelocitySmoothTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public CharacterAnimationView() { }

	public override void ApplyVelocity(float speed, float vx, float vy) { }

	public void ClearThrow() { }

	private void CrossFadeToStop(StopAnimationType stopAnimationType) { }

	public void CrossFadeToTurnAroundStop() { }

	public void ExitStateDriving() { }

	public void ExitStateKnockdown() { }

	public void ExitStateTurn() { }

	public void ForcePlay(int id) { }

	[CompilerGenerated]
	public AnimationStateAssistant get_AnimationStateAssistant() { }

	public Animator get_Animator() { }

	[CompilerGenerated]
	public AnimatorEventView get_AnimatorEventView() { }

	public bool get_CanCrossFadeToTurnAroundStop() { }

	[CompilerGenerated]
	public CharacterTorsoDeformationView get_CharacterTorsoDeformationView() { }

	[CompilerGenerated]
	public CharacterHeadManualControlView get_HeadManualControlView() { }

	public bool get_IsStartStopMode() { }

	[CompilerGenerated]
	public float get_LayerChangeSpeed() { }

	public float get_SprintTurnAngle() { }

	public float get_StartStopThreshold() { }

	public float get_StopMoveThreshold() { }

	[CompilerGenerated]
	public bool get_SupportsSprintTurn() { }

	[CompilerGenerated]
	public override float get_VelocityChangeAcceleration() { }

	[CompilerGenerated]
	public override float get_VelocityChangeSpeed() { }

	[CompilerGenerated]
	public override float get_VelocitySmoothTime() { }

	public RuntimeAnimatorController GetController() { }

	public float GetLayerWeight(Layer layer) { }

	private StopAnimationType GetStopAnimationType() { }

	private int GetStopHash(StopAnimationType stopAnimationType, bool rightFootUp, bool isSprinting) { }

	public bool IsInTransition(Layer layer) { }

	public void Loot() { }

	public void MeleeAttack(int type) { }

	public void PlayEmotion(int index) { }

	private void PrepareDeath(bool inWater) { }

	public void ResetGrenadeSwing() { }

	public override void ResetOnDisposeContent() { }

	public void ResetReload() { }

	public void ResetTrigger(int id) { }

	private void SaveLastVelocity() { }

	[CompilerGenerated]
	private void set_AnimationStateAssistant(AnimationStateAssistant value) { }

	[CompilerGenerated]
	private void set_AnimatorEventView(AnimatorEventView value) { }

	[CompilerGenerated]
	private void set_CharacterTorsoDeformationView(CharacterTorsoDeformationView value) { }

	[CompilerGenerated]
	private void set_HeadManualControlView(CharacterHeadManualControlView value) { }

	[CompilerGenerated]
	private void set_LayerChangeSpeed(float value) { }

	[CompilerGenerated]
	private void set_SupportsSprintTurn(bool value) { }

	[CompilerGenerated]
	private void set_VelocityChangeAcceleration(float value) { }

	[CompilerGenerated]
	private void set_VelocityChangeSpeed(float value) { }

	[CompilerGenerated]
	private void set_VelocitySmoothTime(float value) { }

	public void SetAfflicted(bool isAfflicted) { }

	public void SetAfflictionIsSuspended(bool afflictionIsSuspended) { }

	public void SetAim(float y) { }

	public void SetArmedFlag(bool isArmed) { }

	public void SetArmedWeight(float armed) { }

	public void SetArrest(bool isArrest) { }

	public void SetArrested(bool isArrested) { }

	public void SetArrestedImmediately() { }

	public void SetArrestedTrigger(ArrestedEnterState enterState) { }

	public void SetBoxing(bool inBoxingStance) { }

	public void SetBoxing(float boxingValue) { }

	public void SetBreakCollider(bool value) { }

	public void SetCarDriverLookDirection(float carMoveDirectionX, float carMoveDirectionZ) { }

	public void SetCargoCarrying(bool isCargoCarrying) { }

	public void SetCarryingInstantly(CargoCarryType carryType) { }

	public void SetCharging(bool isCharging) { }

	public void SetController(RuntimeAnimatorController controller, int keepStateLayersMask = -1) { }

	public void SetCrouch(float crouch) { }

	public void SetDead(bool isDead) { }

	public void SetDeath(bool isInstant, bool inWater) { }

	public void SetDriving(int slotIndex, bool hasAnim) { }

	public void SetGettingArrested(bool isGettingArrested) { }

	public void SetGettingLiberated(bool isGettingLiberated) { }

	public void SetGrenadeSwing(float weight) { }

	public void SetGrenadeWasThrown(bool wasThrown) { }

	public void SetHelicopterDrivingInput(float yaw, float pitch, float roll) { }

	public void SetInEmotion(bool inEmotion) { }

	public void SetInKnockout(bool inKnockout) { }

	public void SetInterruptArresting(bool isInterruptArresting) { }

	public void SetIsPolice(bool value) { }

	public void SetIsTurning(bool isTurning) { }

	public void SetItemIndex(int index) { }

	public void SetKnockdown(KnockdownDirection direction) { }

	public void SetKnockoutDirection(float x, float z) { }

	public void SetLayerWeight(Layer layer, float weight) { }

	public void SetLooting(bool isLooting) { }

	public void SetMakingItemAction(bool value) { }

	public void SetMoveAnimationSpeed(float speed) { }

	public void SetMovementInputActive(bool movementInputActive, bool allowStopAnimation) { }

	public void SetMoveMode(Vector2 moveMode) { }

	public void SetPistolInHands(bool isPistolInHands) { }

	public void SetProgressArresting(float progress) { }

	public void SetProgressEmotion(float progress) { }

	public void SetProgressGettingArrested(float progress) { }

	public void SetProgressGettingLiberated(float progress) { }

	public void SetProgressKnockdown(float value) { }

	public void SetProgressKnockoutGetDown(float value) { }

	public void SetProgressKnockoutGetUp(float value) { }

	public void SetProgressLoot(float progress) { }

	public void SetProgressMeleeAttack(float progress) { }

	public void SetProgressReload(float progress) { }

	public void SetProgressTakeWeapon(float progress) { }

	public void SetProgressTurn(float progress) { }

	public void SetProgressUseItem(float progress) { }

	public void SetPutMaskPhase(int phase) { }

	public void SetPutMaskProgress(float progress) { }

	public void SetReload() { }

	public void SetReloading(bool isReloading) { }

	public void SetResurrect() { }

	public void SetReviving(bool isReviving) { }

	public void SetRifleInHands(bool isRifleInHands) { }

	public void SetSearchingTrash(bool isSearchingTrash) { }

	public void SetSprint(float sprint, bool isSprinting) { }

	public void SetSprintTurn(float weight) { }

	public void SetStartingEngine(bool isStartingEngine) { }

	public void SetStartStop(bool isStartStopMode) { }

	public void SetState(State state) { }

	public void SetSurrendering(bool isSurrendering) { }

	public void SetSurrenderInstantly() { }

	public void SetTakingWeapon(bool value) { }

	public void SetTurning(bool isLeftSide) { }

	public void SetUnlocking(bool isUnlocking) { }

	public void StartBecomeRobber() { }

	public void StartCarrying(CargoCarryType carryType) { }

	public void StopMeleeAttack() { }

	public void Surrender() { }

	public void TakeItem() { }

	public void Throw() { }

	public void ToggleKnockout() { }

}

