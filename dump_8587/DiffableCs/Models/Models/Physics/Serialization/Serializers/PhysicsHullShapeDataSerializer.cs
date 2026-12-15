namespace Models.Physics.Serialization.Serializers;

public class PhysicsHullShapeDataSerializer : ISerializer<HullShapeData>
{
	private readonly ISerializer<NativeArray`1<float3>> _verticesSerializer; //Field offset: 0x10
	private readonly ISerializer<NativeArray`1<HullHalfEdgeData>> _edgesSerializer; //Field offset: 0x18
	private readonly ISerializer<NativeArray`1<HullFaceData>> _facesSerializer; //Field offset: 0x20
	private readonly ISerializer<NativeArray`1<PlaneData>> _planesSerializer; //Field offset: 0x28
	private readonly ISerializer<float3> _vector3Serializer; //Field offset: 0x30

	public PhysicsHullShapeDataSerializer() { }

	public override void Put(HullShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out HullShapeData value) { }

}

