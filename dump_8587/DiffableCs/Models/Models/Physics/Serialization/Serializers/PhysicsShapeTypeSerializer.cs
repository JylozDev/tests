namespace Models.Physics.Serialization.Serializers;

public class PhysicsShapeTypeSerializer : ISerializer<ShapeType>
{

	public PhysicsShapeTypeSerializer() { }

	public override void Put(ShapeType value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out ShapeType value) { }

}

