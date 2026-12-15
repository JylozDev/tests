namespace Models.Physics.Serialization.Serializers;

public class PhysicsDistanceNormalConstraintDataSerializer : ISerializer<DistanceNormalConstraintData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10
	private readonly ISerializer<PhysicsBodyId> _bodyIdSerializer; //Field offset: 0x18

	public PhysicsDistanceNormalConstraintDataSerializer() { }

	public override void Put(DistanceNormalConstraintData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out DistanceNormalConstraintData value) { }

}

