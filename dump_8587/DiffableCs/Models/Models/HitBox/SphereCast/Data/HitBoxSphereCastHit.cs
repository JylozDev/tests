namespace Models.HitBox.SphereCast.Data;

public struct HitBoxSphereCastHit
{
	public PhysicsBodyId ContactBodyId; //Field offset: 0x0
	public int ContactHitBoxId; //Field offset: 0x8
	public bool ContactOverlap; //Field offset: 0xC
	public Vector3 ContactPosition; //Field offset: 0x10
	public Vector3 ContactNormal; //Field offset: 0x1C
	public float ContactDistance; //Field offset: 0x28
	public byte ContactSurfaceType; //Field offset: 0x2C

	public virtual string ToString() { }

}

