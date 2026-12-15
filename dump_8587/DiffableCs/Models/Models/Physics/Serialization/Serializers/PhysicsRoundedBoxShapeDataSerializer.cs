namespace Models.Physics.Serialization.Serializers;

public class PhysicsRoundedBoxShapeDataSerializer : ISerializer<RoundedBoxShapeData>
{

	public PhysicsRoundedBoxShapeDataSerializer() { }

	public override void Put(RoundedBoxShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out RoundedBoxShapeData value) { }

}

