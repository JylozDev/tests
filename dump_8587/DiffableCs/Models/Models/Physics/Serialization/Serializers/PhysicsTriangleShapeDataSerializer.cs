namespace Models.Physics.Serialization.Serializers;

public class PhysicsTriangleShapeDataSerializer : ISerializer<TriangleShapeData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10

	public PhysicsTriangleShapeDataSerializer() { }

	public override void Put(TriangleShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out TriangleShapeData value) { }

}

