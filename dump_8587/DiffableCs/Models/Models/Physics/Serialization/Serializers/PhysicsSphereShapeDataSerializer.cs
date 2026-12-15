namespace Models.Physics.Serialization.Serializers;

public class PhysicsSphereShapeDataSerializer : ISerializer<SphereShapeData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10

	public PhysicsSphereShapeDataSerializer() { }

	public override void Put(SphereShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out SphereShapeData value) { }

}

