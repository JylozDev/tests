namespace Models.Physics.Utils;

public struct RaycastHit
{
	public PhysicsBodyId ContactBodyId; //Field offset: 0x0
	public Vector3 ContactPosition; //Field offset: 0x8
	public Vector3 ContactNormal; //Field offset: 0x14
	public float ContactSqrDistance; //Field offset: 0x20
	public int HitType; //Field offset: 0x24
	public byte SurfaceType; //Field offset: 0x28

	public virtual string ToString() { }

}

