namespace Models.Models.CharacterController;

public class CharacterControllerModel
{
	private readonly BodyIdModel _bodyIdModel; //Field offset: 0x10
	private readonly ICapsuleColliderParamsModel _capsuleColliderParams; //Field offset: 0x18
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _state; //Field offset: 0x20
	private readonly CharacterControllerGroundModel _characterControllerGround; //Field offset: 0x28
	private readonly CharacterControllerWaterModel _characterControllerWater; //Field offset: 0x30
	private readonly GroundConstraintsModel _groundConstraintsModel; //Field offset: 0x38
	private readonly WaterConstraintsModel _waterConstraintsModel; //Field offset: 0x40
	private readonly CharacterControllerData _data; //Field offset: 0x48
	[CompilerGenerated]
	private readonly PhysicsCharacterConfig <Config>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private float <HeightAboveWater>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <ForwardMovementConstraintContains>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private int <ForwardMovementConstraintId1>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private int <ForwardMovementConstraintId2>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private Vector2 <MoveInput>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Vector3 <LookInput>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private Vector3 <InputVelocityDirection>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private float <InputVelocityMagnitude>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private float <AirIntegratedVelocityY>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private float <AirControlIntegratedVelocityX>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private float <AirControlIntegratedVelocityZ>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private Vector3 <ImpulseVelocity>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private bool <JumpEvent>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	private CharacterMovementType <CharacterMovementType>k__BackingField; //Field offset: 0xA8

	public float AirControlIntegratedVelocityX
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 591
	}

	public float AirControlIntegratedVelocityZ
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public float AirControlVelocityX
	{
		 get { } //Length: 79
		 set { } //Length: 98
	}

	public float AirControlVelocityZ
	{
		 get { } //Length: 79
		 set { } //Length: 98
	}

	public float AirIntegratedVelocityY
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public float AirVelocityY
	{
		 get { } //Length: 79
		 set { } //Length: 88
	}

	public PhysicsBodyId BodyId
	{
		 get { } //Length: 27
	}

	public float CapsuleColliderDistanceToGround
	{
		 get { } //Length: 73
	}

	public float CapsuleColliderLength
	{
		 get { } //Length: 73
	}

	public float CapsuleColliderRadius
	{
		 get { } //Length: 70
	}

	public CharacterMovementType CharacterMovementType
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public PhysicsCharacterConfig Config
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private bool ForwardMovementConstraintContains
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int ForwardMovementConstraintId1
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int ForwardMovementConstraintId2
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool GroundConstraintContains
	{
		 get { } //Length: 27
	}

	public int GroundConstraintId
	{
		 get { } //Length: 26
	}

	public bool GroundFound
	{
		 get { } //Length: 27
	}

	public Vector3 GroundNormal
	{
		 get { } //Length: 41
	}

	public Vector3 GroundPoint
	{
		 get { } //Length: 41
	}

	public byte GroundSurfaceType
	{
		 get { } //Length: 76
	}

	public private float HeightAboveWater
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public Vector3 ImpulseVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public Vector3 InputVelocityDirection
	{
		[CompilerGenerated]
		 get { } //Length: 22
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public float InputVelocityMagnitude
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public bool JumpEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Vector3 LastInputVelocity
	{
		 get { } //Length: 287
		 set { } //Length: 208
	}

	public float LastInputVelocityX
	{
		 get { } //Length: 79
		 set { } //Length: 88
	}

	public float LastInputVelocityY
	{
		 get { } //Length: 79
		 set { } //Length: 88
	}

	public float LastInputVelocityZ
	{
		 get { } //Length: 79
		 set { } //Length: 88
	}

	public private Vector3 LookInput
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Vector2 MoveInput
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public CharacterControllerStateDescription State
	{
		 get { } //Length: 70
	}

	public byte StuckInFallingStateCounter
	{
		 get { } //Length: 79
		 set { } //Length: 88
	}

	public bool WaterConstraintContains
	{
		 get { } //Length: 27
	}

	public int WaterConstraintId
	{
		 get { } //Length: 26
	}

	public bool WaterFound
	{
		 get { } //Length: 27
	}

	public bool WaterFoundByCollision
	{
		 get { } //Length: 70
	}

	public bool WaterFoundBySphereCast
	{
		 get { } //Length: 30
	}

	public int WaterZoneEntityIdByCollision
	{
		 get { } //Length: 66
	}

	public int WaterZoneEntityIdBySphereCast
	{
		 get { } //Length: 26
	}

	public float WaterZoneSurfacePlaneDistance
	{
		 get { } //Length: 28
	}

	public CharacterControllerModel(BodyIdModel bodyIdModel, ICapsuleColliderParamsModel capsuleColliderParams, IPrimitiveModel<CharacterControllerStateDescription> state, CharacterControllerGroundModel characterControllerGround, CharacterControllerWaterModel characterControllerWater, GroundConstraintsModel groundConstraintsModel, WaterConstraintsModel waterConstraintsModel, PhysicsCharacterConfig config, CharacterControllerData data) { }

	public void ClearForwardMovementConstraint() { }

	public void ClearGround() { }

	public void ClearGroundConstraint() { }

	public void ClearWater() { }

	public void ClearWaterByCollision() { }

	public void ClearWaterBySphereCast() { }

	public void ClearWaterConstraint() { }

	[CompilerGenerated]
	public float get_AirControlIntegratedVelocityX() { }

	[CompilerGenerated]
	public float get_AirControlIntegratedVelocityZ() { }

	public float get_AirControlVelocityX() { }

	public float get_AirControlVelocityZ() { }

	[CompilerGenerated]
	public float get_AirIntegratedVelocityY() { }

	public float get_AirVelocityY() { }

	public PhysicsBodyId get_BodyId() { }

	public float get_CapsuleColliderDistanceToGround() { }

	public float get_CapsuleColliderLength() { }

	public float get_CapsuleColliderRadius() { }

	[CompilerGenerated]
	public CharacterMovementType get_CharacterMovementType() { }

	[CompilerGenerated]
	public PhysicsCharacterConfig get_Config() { }

	[CompilerGenerated]
	public bool get_ForwardMovementConstraintContains() { }

	[CompilerGenerated]
	public int get_ForwardMovementConstraintId1() { }

	[CompilerGenerated]
	public int get_ForwardMovementConstraintId2() { }

	public bool get_GroundConstraintContains() { }

	public int get_GroundConstraintId() { }

	public bool get_GroundFound() { }

	public Vector3 get_GroundNormal() { }

	public Vector3 get_GroundPoint() { }

	public byte get_GroundSurfaceType() { }

	[CompilerGenerated]
	public float get_HeightAboveWater() { }

	[CompilerGenerated]
	public Vector3 get_ImpulseVelocity() { }

	[CompilerGenerated]
	public Vector3 get_InputVelocityDirection() { }

	[CompilerGenerated]
	public float get_InputVelocityMagnitude() { }

	[CompilerGenerated]
	public bool get_JumpEvent() { }

	public Vector3 get_LastInputVelocity() { }

	public float get_LastInputVelocityX() { }

	public float get_LastInputVelocityY() { }

	public float get_LastInputVelocityZ() { }

	[CompilerGenerated]
	public Vector3 get_LookInput() { }

	[CompilerGenerated]
	public Vector2 get_MoveInput() { }

	public CharacterControllerStateDescription get_State() { }

	public byte get_StuckInFallingStateCounter() { }

	public bool get_WaterConstraintContains() { }

	public int get_WaterConstraintId() { }

	public bool get_WaterFound() { }

	public bool get_WaterFoundByCollision() { }

	public bool get_WaterFoundBySphereCast() { }

	public int get_WaterZoneEntityIdByCollision() { }

	public int get_WaterZoneEntityIdBySphereCast() { }

	public float get_WaterZoneSurfacePlaneDistance() { }

	public void IntegrateVelocity(float oldVelocity, float acceleration, float dt, out float newVelocity, out float newIntegratedVelocity) { }

	public void RecalculateVelocityByIntegratedVelocity(float integratedVelocity, float acceleration, float dt, out float newVelocity, out float newIntegratedVelocity) { }

	[CompilerGenerated]
	public void set_AirControlIntegratedVelocityX(float value) { }

	[CompilerGenerated]
	public void set_AirControlIntegratedVelocityZ(float value) { }

	public void set_AirControlVelocityX(float value) { }

	public void set_AirControlVelocityZ(float value) { }

	[CompilerGenerated]
	public void set_AirIntegratedVelocityY(float value) { }

	public void set_AirVelocityY(float value) { }

	[CompilerGenerated]
	public void set_CharacterMovementType(CharacterMovementType value) { }

	[CompilerGenerated]
	private void set_ForwardMovementConstraintContains(bool value) { }

	[CompilerGenerated]
	private void set_ForwardMovementConstraintId1(int value) { }

	[CompilerGenerated]
	private void set_ForwardMovementConstraintId2(int value) { }

	[CompilerGenerated]
	private void set_HeightAboveWater(float value) { }

	[CompilerGenerated]
	public void set_ImpulseVelocity(Vector3 value) { }

	[CompilerGenerated]
	public void set_InputVelocityDirection(Vector3 value) { }

	[CompilerGenerated]
	public void set_InputVelocityMagnitude(float value) { }

	[CompilerGenerated]
	public void set_JumpEvent(bool value) { }

	public void set_LastInputVelocity(Vector3 value) { }

	public void set_LastInputVelocityX(float value) { }

	public void set_LastInputVelocityY(float value) { }

	public void set_LastInputVelocityZ(float value) { }

	[CompilerGenerated]
	private void set_LookInput(Vector3 value) { }

	[CompilerGenerated]
	private void set_MoveInput(Vector2 value) { }

	public void set_StuckInFallingStateCounter(byte value) { }

	public void SetCapsuleColliderParams(float radius, float length, float distanceToGround) { }

	public void SetForwardMovementConstraint(int id1, int id2) { }

	public void SetGroundConstraint(int id) { }

	public void SetHeightAboveWater(float heightAboveWater) { }

	public void SetInput(Vector2 move, Vector3 look) { }

	public void SetState(CharacterControllerStateDescription state) { }

	public void SetWater(float waterZoneSurfacePlaneDistance) { }

	public void SetWaterByCollision(int waterZoneEntityId) { }

	public void SetWaterBySphereCast(int waterZoneEntityId) { }

	public void SetWaterConstraint(int id) { }

	public void UpdateGround(bool groundFound, Vector3 groundPoint, Vector3 groundNormal, byte groundSurfaceType) { }

}

