namespace Models.Physics.Serialization.Serializers;

public class PhysicsConstraintPointersDataSerializer : ISerializer<ConstraintPointersData>
{

	public PhysicsConstraintPointersDataSerializer() { }

	public override void Put(ConstraintPointersData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out ConstraintPointersData value) { }

}

