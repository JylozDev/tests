namespace Models.Physics.Serialization.Serializers;

public class PhysicsStaticTriangleShapeDataSerializer : ISerializer<StaticTriangleShapeData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10

	public PhysicsStaticTriangleShapeDataSerializer() { }

	public override void Put(StaticTriangleShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out StaticTriangleShapeData value) { }

}

