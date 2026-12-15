namespace Models.Physics.Contacts.Data;

public struct PhysicsBodiesContactEventData
{
	public PhysicsBodyId BodyId1; //Field offset: 0x0
	public PhysicsBodyId BodyId2; //Field offset: 0x8
	public Vector3 ContactNormalOnBody2; //Field offset: 0x10

}

