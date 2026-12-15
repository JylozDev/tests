namespace Models.Physics.Serialization.Serializers;

public class PhysicsCompoundShapeDataSerializer : ISerializer<CompoundShapeData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10

	public PhysicsCompoundShapeDataSerializer() { }

	public override void Put(CompoundShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out CompoundShapeData value) { }

}

