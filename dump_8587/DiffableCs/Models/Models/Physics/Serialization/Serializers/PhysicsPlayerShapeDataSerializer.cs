namespace Models.Physics.Serialization.Serializers;

public class PhysicsPlayerShapeDataSerializer : ISerializer<PlayerShapeData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10

	public PhysicsPlayerShapeDataSerializer() { }

	public override void Put(PlayerShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PlayerShapeData value) { }

}

