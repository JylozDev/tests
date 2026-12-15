namespace Models.Physics.Serialization.Serializers;

public class PhysicsStaticBoxShapeDataSerializer : ISerializer<StaticBoxShapeData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10
	private readonly ISerializer<Quaternion> _quaternionSerializer; //Field offset: 0x18

	public PhysicsStaticBoxShapeDataSerializer() { }

	public override void Put(StaticBoxShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out StaticBoxShapeData value) { }

}

