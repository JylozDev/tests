namespace Models.Physics.Serialization.Serializers;

public class PhysicsStaticBodyDataSerializer : ISerializer<StaticBodyData>
{
	private readonly ISerializer<StaticShapeType> _staticShapeTypeSerializer; //Field offset: 0x10

	public PhysicsStaticBodyDataSerializer() { }

	public override void Put(StaticBodyData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out StaticBodyData value) { }

}

