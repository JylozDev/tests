namespace Models.Physics.Serialization.Serializers;

public class PhysicsRegularGridNodeDataSerializer : ISerializer<PhysicsRegularGridNodeData>
{

	public PhysicsRegularGridNodeDataSerializer() { }

	public override void Put(PhysicsRegularGridNodeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsRegularGridNodeData value) { }

}

