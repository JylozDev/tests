namespace Models.Physics.Serialization.Serializers;

public class PhysicsStaticContactConstraintDataSerializer : ISerializer<StaticContactConstraintData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10
	private readonly ISerializer<PhysicsBodyId> _bodyIdSerializer; //Field offset: 0x18

	public PhysicsStaticContactConstraintDataSerializer() { }

	public override void Put(StaticContactConstraintData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out StaticContactConstraintData value) { }

}

