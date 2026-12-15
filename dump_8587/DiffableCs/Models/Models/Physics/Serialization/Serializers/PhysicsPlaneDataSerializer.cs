namespace Models.Physics.Serialization.Serializers;

public class PhysicsPlaneDataSerializer : ISerializer<PlaneData>
{
	private readonly ISerializer<float3> _vector3Serializer; //Field offset: 0x10

	public PhysicsPlaneDataSerializer() { }

	public override void Put(PlaneData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PlaneData value) { }

}

