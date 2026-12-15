namespace Game.Battle.PhysicsDebug.View.Helicopter;

public class PhysicsDebugHelicopterWheelView : MonoBehaviour
{
	public bool GroundFound; //Field offset: 0x20
	public float GroundContactDistance; //Field offset: 0x24
	public float SpringLengthFromData; //Field offset: 0x28
	public float SpringLengthCalculated; //Field offset: 0x2C
	public float SpringContactDepth; //Field offset: 0x30
	public float SpringContactSpeed; //Field offset: 0x34
	public float ContactDepth; //Field offset: 0x38
	public float ContactSpeed; //Field offset: 0x3C
	public float Stiffness; //Field offset: 0x40
	public float Damper; //Field offset: 0x44
	public float LinkVelocityAlongSuspensionDirection; //Field offset: 0x48
	public float IdleForce; //Field offset: 0x4C
	public float StiffnessForce; //Field offset: 0x50
	public float DamperForce; //Field offset: 0x54
	public float TotalForce; //Field offset: 0x58

	public PhysicsDebugHelicopterWheelView() { }

}

