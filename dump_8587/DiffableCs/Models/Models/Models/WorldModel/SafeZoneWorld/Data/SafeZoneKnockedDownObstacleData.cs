namespace Models.Models.WorldModel.SafeZoneWorld.Data;

public class SafeZoneKnockedDownObstacleData
{
	public readonly HashSet<PhysicsBodyId> BodyIds; //Field offset: 0x10
	public Single[] CenterOfMassTransformMatrix; //Field offset: 0x18
	public float BoundingBoxLocalPositionX; //Field offset: 0x20
	public float BoundingBoxLocalPositionY; //Field offset: 0x24
	public float BoundingBoxLocalPositionZ; //Field offset: 0x28
	public float BoundingBoxSizeX; //Field offset: 0x2C
	public float BoundingBoxSizeY; //Field offset: 0x30
	public float BoundingBoxSizeZ; //Field offset: 0x34

	public SafeZoneKnockedDownObstacleData() { }

}

