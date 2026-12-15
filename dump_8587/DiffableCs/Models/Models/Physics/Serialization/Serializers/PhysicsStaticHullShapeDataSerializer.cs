namespace Models.Physics.Serialization.Serializers;

public class PhysicsStaticHullShapeDataSerializer : ISerializer<StaticHullShapeData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10
	private readonly ISerializer<Quaternion> _quaternionSerializer; //Field offset: 0x18

	public PhysicsStaticHullShapeDataSerializer() { }

	public override void Put(StaticHullShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out StaticHullShapeData value) { }

}

