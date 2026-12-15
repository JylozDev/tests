namespace Models.Physics.Serialization.Serializers;

public class PhysicsShapeLocalTransformDataSerializer : ISerializer<PhysicsShapeLocalTransformData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10
	private readonly ISerializer<Quaternion> _quaternionSerializer; //Field offset: 0x18

	public PhysicsShapeLocalTransformDataSerializer() { }

	public override void Put(PhysicsShapeLocalTransformData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsShapeLocalTransformData value) { }

}

