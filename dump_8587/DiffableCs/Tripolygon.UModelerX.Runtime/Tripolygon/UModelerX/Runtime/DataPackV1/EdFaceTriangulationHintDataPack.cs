namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct EdFaceTriangulationHintDataPack
{
	[Key(0)]
	public int faceID; //Field offset: 0x0
	[Key(1)]
	public Int32[] v0Collection; //Field offset: 0x8
	[Key(2)]
	public Int32[] v1Collection; //Field offset: 0x10

	public EdFaceTriangulationHint Deserialize() { }

	public void Serialize(EdFaceTriangulationHint faceTriangulationHint) { }

}

