namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct EdEdgePoolDataPack
{
	[Key(0)]
	public Int32[] v0; //Field offset: 0x0
	[Key(1)]
	public Int32[] v1; //Field offset: 0x8
	[Key(2)]
	public Int32[] loop; //Field offset: 0x10
	[Key(3)]
	public Int32[] v0DLPrevEdge; //Field offset: 0x18
	[Key(4)]
	public Int32[] v0DLNextEdge; //Field offset: 0x20
	[Key(5)]
	public Int32[] v1DLPrevEdge; //Field offset: 0x28
	[Key(6)]
	public Int32[] v1DLNextEdge; //Field offset: 0x30
	[Key(7)]
	public EEdRenderableFlag[] renderableFlags; //Field offset: 0x38

	internal void Deserialize(EdEdgePool edgePool) { }

	public void Serialize(EdEdgePool edgePool) { }

}

