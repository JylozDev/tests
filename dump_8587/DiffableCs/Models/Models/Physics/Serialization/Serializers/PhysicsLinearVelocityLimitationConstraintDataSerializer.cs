namespace Models.Physics.Serialization.Serializers;

public class PhysicsLinearVelocityLimitationConstraintDataSerializer : ISerializer<LinearVelocityLimitationConstraintData>
{
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x10
	private readonly ISerializer<PhysicsBodyId> _bodyIdSerializer; //Field offset: 0x18

	public PhysicsLinearVelocityLimitationConstraintDataSerializer() { }

	public override void Put(LinearVelocityLimitationConstraintData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out LinearVelocityLimitationConstraintData value) { }

}

