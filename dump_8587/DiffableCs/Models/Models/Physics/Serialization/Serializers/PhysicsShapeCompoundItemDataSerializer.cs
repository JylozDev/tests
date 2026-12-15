namespace Models.Physics.Serialization.Serializers;

public class PhysicsShapeCompoundItemDataSerializer : ISerializer<PhysicsShapeCompoundItemData>
{
	private readonly ISerializer<ShapeType> _shapeTypeSerializer; //Field offset: 0x10

	public PhysicsShapeCompoundItemDataSerializer() { }

	public override void Put(PhysicsShapeCompoundItemData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsShapeCompoundItemData value) { }

}

