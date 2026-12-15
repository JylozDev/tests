namespace Models.Physics.Serialization.Serializers;

public class PhysicsHullHalfEdgeDataSerializer : ISerializer<HullHalfEdgeData>
{

	public PhysicsHullHalfEdgeDataSerializer() { }

	public override void Put(HullHalfEdgeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out HullHalfEdgeData value) { }

}

