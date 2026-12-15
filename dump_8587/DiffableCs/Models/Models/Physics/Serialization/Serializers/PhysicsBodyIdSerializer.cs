namespace Models.Physics.Serialization.Serializers;

public class PhysicsBodyIdSerializer : ISerializer<PhysicsBodyId>
{
	private readonly PhysicsBodyIdTypeSerializer _bodyIdTypeSerializer; //Field offset: 0x10

	public PhysicsBodyIdSerializer() { }

	public override void Put(PhysicsBodyId value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsBodyId value) { }

}

