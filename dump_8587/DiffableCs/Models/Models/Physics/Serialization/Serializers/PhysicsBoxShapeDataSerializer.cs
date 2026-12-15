namespace Models.Physics.Serialization.Serializers;

public class PhysicsBoxShapeDataSerializer : ISerializer<BoxShapeData>
{

	public PhysicsBoxShapeDataSerializer() { }

	public override void Put(BoxShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out BoxShapeData value) { }

}

