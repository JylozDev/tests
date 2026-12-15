namespace Game.Battle;

public class PlayerCameraViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private float <AnimCameraRotationTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private float <AnimCameraMoveTime>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private float <AnimCameraMoveHorizontalDistance>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private float <HidePlayerCameraDistance>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[SerializeField]
	private float <CarCameraRotationDelay>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private float <CarCameraRotationSpeed>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	private float <CarCameraRotationAngle>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <DefaultNearClipPlane>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[Header("Car camera shaking")]
	[SerializeField]
	private float <CarSpeedLimit>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <MaxAmplitudeGain>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private float <MaxFrequencyGain>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private float <Duration>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[Header("Aiming")]
	[SerializeField]
	private float <AimedNearClipPlane>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private float <AimModeSwitchTime>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[SerializeField]
	private float <MinimalAimingOutTime>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <ShoulderSwitchCurve>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private float <ShoulderSwitchDuration>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Header("Crouch character dithering")]
	[SerializeField]
	private float <CrouchDitheringStartPitch>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[SerializeField]
	private float <CrouchDitheringFullPitch>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <CrouchDitheringMaxAmount>k__BackingField; //Field offset: 0x6C

	public private float AimedNearClipPlane
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float AimModeSwitchTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float AnimCameraMoveHorizontalDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float AnimCameraMoveTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float AnimCameraRotationTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CarCameraRotationAngle
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CarCameraRotationDelay
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CarCameraRotationSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CarSpeedLimit
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CrouchDitheringFullPitch
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CrouchDitheringMaxAmount
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CrouchDitheringStartPitch
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float DefaultNearClipPlane
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float Duration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float HidePlayerCameraDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MaxAmplitudeGain
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MaxFrequencyGain
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MinimalAimingOutTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private AnimationCurve ShoulderSwitchCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float ShoulderSwitchDuration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public PlayerCameraViewDescriptions() { }

	[CompilerGenerated]
	public float get_AimedNearClipPlane() { }

	[CompilerGenerated]
	public float get_AimModeSwitchTime() { }

	[CompilerGenerated]
	public float get_AnimCameraMoveHorizontalDistance() { }

	[CompilerGenerated]
	public float get_AnimCameraMoveTime() { }

	[CompilerGenerated]
	public float get_AnimCameraRotationTime() { }

	[CompilerGenerated]
	public float get_CarCameraRotationAngle() { }

	[CompilerGenerated]
	public float get_CarCameraRotationDelay() { }

	[CompilerGenerated]
	public float get_CarCameraRotationSpeed() { }

	[CompilerGenerated]
	public float get_CarSpeedLimit() { }

	[CompilerGenerated]
	public float get_CrouchDitheringFullPitch() { }

	[CompilerGenerated]
	public float get_CrouchDitheringMaxAmount() { }

	[CompilerGenerated]
	public float get_CrouchDitheringStartPitch() { }

	[CompilerGenerated]
	public float get_DefaultNearClipPlane() { }

	[CompilerGenerated]
	public float get_Duration() { }

	[CompilerGenerated]
	public float get_HidePlayerCameraDistance() { }

	[CompilerGenerated]
	public float get_MaxAmplitudeGain() { }

	[CompilerGenerated]
	public float get_MaxFrequencyGain() { }

	[CompilerGenerated]
	public float get_MinimalAimingOutTime() { }

	[CompilerGenerated]
	public AnimationCurve get_ShoulderSwitchCurve() { }

	[CompilerGenerated]
	public float get_ShoulderSwitchDuration() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_AimedNearClipPlane(float value) { }

	[CompilerGenerated]
	private void set_AimModeSwitchTime(float value) { }

	[CompilerGenerated]
	private void set_AnimCameraMoveHorizontalDistance(float value) { }

	[CompilerGenerated]
	private void set_AnimCameraMoveTime(float value) { }

	[CompilerGenerated]
	private void set_AnimCameraRotationTime(float value) { }

	[CompilerGenerated]
	private void set_CarCameraRotationAngle(float value) { }

	[CompilerGenerated]
	private void set_CarCameraRotationDelay(float value) { }

	[CompilerGenerated]
	private void set_CarCameraRotationSpeed(float value) { }

	[CompilerGenerated]
	private void set_CarSpeedLimit(float value) { }

	[CompilerGenerated]
	private void set_CrouchDitheringFullPitch(float value) { }

	[CompilerGenerated]
	private void set_CrouchDitheringMaxAmount(float value) { }

	[CompilerGenerated]
	private void set_CrouchDitheringStartPitch(float value) { }

	[CompilerGenerated]
	private void set_DefaultNearClipPlane(float value) { }

	[CompilerGenerated]
	private void set_Duration(float value) { }

	[CompilerGenerated]
	private void set_HidePlayerCameraDistance(float value) { }

	[CompilerGenerated]
	private void set_MaxAmplitudeGain(float value) { }

	[CompilerGenerated]
	private void set_MaxFrequencyGain(float value) { }

	[CompilerGenerated]
	private void set_MinimalAimingOutTime(float value) { }

	[CompilerGenerated]
	private void set_ShoulderSwitchCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_ShoulderSwitchDuration(float value) { }

}

