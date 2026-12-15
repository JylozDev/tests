namespace Models.Physics.Serialization.Serializers;

public class PhysicsRuntimeHullShapeDataSerializer : ISerializer<RuntimeHullShapeData>
{

	public PhysicsRuntimeHullShapeDataSerializer() { }

	public override void Put(RuntimeHullShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out RuntimeHullShapeData value) { }

}

