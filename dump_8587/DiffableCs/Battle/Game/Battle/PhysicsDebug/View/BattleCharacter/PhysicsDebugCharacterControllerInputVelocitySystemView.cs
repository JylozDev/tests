namespace Game.Battle.PhysicsDebug.View.BattleCharacter;

public struct PhysicsDebugCharacterControllerInputVelocitySystemView
{
	[Space]
	public CharacterMovementType CharacterMovementType; //Field offset: 0x0
	[Space]
	public Vector3 LastInputVelocityBeforeUpdate; //Field offset: 0x4
	public Vector3 LastInputVelocityAfterUpdate; //Field offset: 0x10
	[Space]
	public float LastInputVelocityMagnitudeBeforeUpdate; //Field offset: 0x1C
	public float LastInputVelocityMagnitudeAfterUpdate; //Field offset: 0x20
	[Space]
	public Vector3 VelocityBasisX; //Field offset: 0x24
	public Vector3 VelocityBasisY; //Field offset: 0x30
	public Vector3 VelocityBasisZ; //Field offset: 0x3C
	[Space]
	public Vector3 TargetInputVelocityDirection; //Field offset: 0x48
	public float TargetInputVelocityMagnitude; //Field offset: 0x54
	[Space]
	public Vector3 InputVelocityDirection; //Field offset: 0x58
	public float InputVelocityMagnitude; //Field offset: 0x64
	public Vector3 LastInputVelocity; //Field offset: 0x68
	[Space]
	public float LastInputVelocityMagnitude; //Field offset: 0x74
	[Header("Debug Draw Settings")]
	[Space]
	public bool ShowVelocityBasis; //Field offset: 0x78
	public bool ShowInputVelocity; //Field offset: 0x79
	public bool ShowTargetVelocity; //Field offset: 0x7A

	[IsReadOnly]
	public void OnDrawGizmos(Transform parent) { }

}

