namespace Models.Physics.Serialization.Serializers;

public class PhysicsCapsuleShapeDataSerializer : ISerializer<CapsuleShapeData>
{

	public PhysicsCapsuleShapeDataSerializer() { }

	public override void Put(CapsuleShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out CapsuleShapeData value) { }

}

