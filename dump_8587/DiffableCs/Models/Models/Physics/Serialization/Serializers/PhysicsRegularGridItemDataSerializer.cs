namespace Models.Physics.Serialization.Serializers;

public class PhysicsRegularGridItemDataSerializer : ISerializer<PhysicsRegularGridItemData>
{

	public PhysicsRegularGridItemDataSerializer() { }

	public override void Put(PhysicsRegularGridItemData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsRegularGridItemData value) { }

}

