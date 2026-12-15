namespace Models.Physics.Serialization.Serializers;

public class PhysicsStaticShapeTypeSerializer : ISerializer<StaticShapeType>
{

	public PhysicsStaticShapeTypeSerializer() { }

	public override void Put(StaticShapeType value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out StaticShapeType value) { }

}

