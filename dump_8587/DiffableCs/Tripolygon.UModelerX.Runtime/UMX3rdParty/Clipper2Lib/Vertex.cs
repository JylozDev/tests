namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(2)]
internal class Vertex
{
	public readonly Point64 pt; //Field offset: 0x10
	public Vertex next; //Field offset: 0x28
	public Vertex prev; //Field offset: 0x30
	public VertexFlags flags; //Field offset: 0x38

	public Vertex(Point64 pt, VertexFlags flags, Vertex prev) { }

}

