namespace Models.Physics.SphereCast.Data;

public struct SphereCastHit
{
	public PhysicsBodyId ContactBodyId; //Field offset: 0x0
	public bool ContactOverlap; //Field offset: 0x8
	public Vector3 ContactPosition; //Field offset: 0xC
	public Vector3 ContactNormal; //Field offset: 0x18
	public float ContactDistance; //Field offset: 0x24
	public byte ContactSurfaceType; //Field offset: 0x28

	public virtual string ToString() { }

}

