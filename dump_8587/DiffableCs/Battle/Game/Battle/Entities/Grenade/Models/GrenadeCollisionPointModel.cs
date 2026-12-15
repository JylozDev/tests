namespace Game.Battle.Entities.Grenade.Models;

public class GrenadeCollisionPointModel
{
	public bool HasLastSourceData; //Field offset: 0x10
	public Vector3 LastSourcePosition; //Field offset: 0x14
	public Vector3 LastSourceVelocity; //Field offset: 0x20
	public long LastSourceTs; //Field offset: 0x30
	public bool HasCollision; //Field offset: 0x38
	public Vector3 CollisionPoint; //Field offset: 0x3C
	public bool HasAdditionalCollisionData; //Field offset: 0x48
	public Vector3 ContactNormalAdditionalCollisionData; //Field offset: 0x4C
	public byte ContactSurfaceTypeAdditionalCollisionData; //Field offset: 0x58

	public GrenadeCollisionPointModel() { }

}

