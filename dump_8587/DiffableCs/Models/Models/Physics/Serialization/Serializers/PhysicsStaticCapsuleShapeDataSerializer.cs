namespace Models.Physics.Serialization.Serializers;

public class PhysicsStaticCapsuleShapeDataSerializer : ISerializer<StaticCapsuleShapeData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10
	private readonly ISerializer<Quaternion> _quaternionSerializer; //Field offset: 0x18

	public PhysicsStaticCapsuleShapeDataSerializer() { }

	public override void Put(StaticCapsuleShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out StaticCapsuleShapeData value) { }

}

