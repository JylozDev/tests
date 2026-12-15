namespace Models.Physics.Serialization.Serializers;

public class PhysicsBodyIdTypeSerializer : ISerializer<PhysicsBodyIdType>
{

	public PhysicsBodyIdTypeSerializer() { }

	public override void Put(PhysicsBodyIdType value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsBodyIdType value) { }

}

