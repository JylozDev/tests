namespace Models.Physics.Serialization.Serializers;

public class PhysicsHullFaceDataSerializer : ISerializer<HullFaceData>
{

	public PhysicsHullFaceDataSerializer() { }

	public override void Put(HullFaceData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out HullFaceData value) { }

}

