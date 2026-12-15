namespace Models.Physics.Serialization.Serializers;

public class PhysicsRegularGridLinkDataSerializer : ISerializer<PhysicsRegularGridLinkData>
{

	public PhysicsRegularGridLinkDataSerializer() { }

	public override void Put(PhysicsRegularGridLinkData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsRegularGridLinkData value) { }

}

