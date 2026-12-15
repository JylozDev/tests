namespace Tripolygon.UModelerX.Runtime;

public class PartialEdMesh
{
	public List<EdVertex> Vertices; //Field offset: 0x10
	public List<EdElemHeader> VertexHeaders; //Field offset: 0x18
	public List<Vector3> Positions; //Field offset: 0x20
	public List<BoneWeight> BoneWeights; //Field offset: 0x28
	public List<Color> Colors; //Field offset: 0x30
	public List<EdEdge> Edges; //Field offset: 0x38
	public List<EdElemHeader> EdgeHeaders; //Field offset: 0x40
	public List<EdLoop> Loops; //Field offset: 0x48
	public List<EdLoopNormal> LoopNormals; //Field offset: 0x50
	public List<EdElemHeader> LoopHeaders; //Field offset: 0x58
	public List<Int32>[] LoopsMultiChannelUV; //Field offset: 0x60
	public List<EdFace> Faces; //Field offset: 0x68
	public List<EdElemHeader> FaceHeaders; //Field offset: 0x70
	public List<EdFaceHole> FaceHoles; //Field offset: 0x78
	public List<EdElemHeader> FaceHoleHeaders; //Field offset: 0x80
	public List<EdUV> UVs; //Field offset: 0x88
	public List<EdElemHeader> UVHeaders; //Field offset: 0x90
	public List<Vector2> UVCoords; //Field offset: 0x98
	public List<EdFaceUVParam> FaceUVParams; //Field offset: 0xA0
	public List<EdElemHeader> FaceUVParamHeaders; //Field offset: 0xA8
	public List<EdFaceColor> FaceColors; //Field offset: 0xB0
	public List<EdElemHeader> FaceColorsHeaders; //Field offset: 0xB8
	public List<EdHotspot> FaceHotspot; //Field offset: 0xC0
	public List<EdElemHeader> FaceHotspotHeaders; //Field offset: 0xC8
	public List<EdCustomNormal> LoopCustomNormal; //Field offset: 0xD0
	public List<EdElemHeader> LoopCustomNormalHeaders; //Field offset: 0xD8
	public List<EdEdgeFlag> EdgeFlag; //Field offset: 0xE0
	public List<EdElemHeader> EdgeFlagHeaders; //Field offset: 0xE8
	public List<EdFaceTriangulationHint> FaceTriangulationHints; //Field offset: 0xF0
	public List<EdElemHeader> FaceTriangulationHintHeaders; //Field offset: 0xF8

	public PartialEdMesh() { }

	public override void AddEdge(int edgeID, EdMesh edMesh) { }

	public override void AddFace(int faceID, EdMesh edMesh) { }

	public override void AddFaceHole(int faceHoleID, EdMesh edMesh) { }

	public override void AddLoop(int loopID, EdMesh edMesh) { }

	public override void AddUV(int uvID, EdMesh edMesh) { }

	public override void AddVertex(int vertexID, EdMesh edMesh) { }

	public override void Clear() { }

	public override void Restore(EdMesh edMesh) { }

}

