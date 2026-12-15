namespace Models.Physics.Serialization.Serializers;

public class PhysicsRigidBodyDataSerializer : ISerializer<RigidBodyData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10
	private readonly ISerializer<Quaternion> _quaternionSerializer; //Field offset: 0x18
	private readonly ISerializer<ShapeType> _shapeTypeSerializer; //Field offset: 0x20

	public PhysicsRigidBodyDataSerializer() { }

	public override void Put(RigidBodyData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out RigidBodyData value) { }

}

