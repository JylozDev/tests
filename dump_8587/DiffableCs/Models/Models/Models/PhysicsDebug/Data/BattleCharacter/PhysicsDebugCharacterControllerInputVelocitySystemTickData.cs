namespace Models.Models.PhysicsDebug.Data.BattleCharacter;

public class PhysicsDebugCharacterControllerInputVelocitySystemTickData
{
	public CharacterMovementType CharacterMovementType; //Field offset: 0x10
	public Vector3 LastInputVelocityBeforeUpdate; //Field offset: 0x14
	public Vector3 LastInputVelocityAfterUpdate; //Field offset: 0x20
	public Vector3 VelocityBasisX; //Field offset: 0x2C
	public Vector3 VelocityBasisY; //Field offset: 0x38
	public Vector3 VelocityBasisZ; //Field offset: 0x44
	public Vector3 TargetInputVelocityDirection; //Field offset: 0x50
	public float TargetInputVelocityMagnitude; //Field offset: 0x5C
	public Vector3 InputVelocityDirection; //Field offset: 0x60
	public float InputVelocityMagnitude; //Field offset: 0x6C
	public Vector3 LastInputVelocity; //Field offset: 0x70

	public PhysicsDebugCharacterControllerInputVelocitySystemTickData() { }

	public void Clear() { }

	public void CopyFrom(PhysicsDebugCharacterControllerInputVelocitySystemTickData source) { }

}

