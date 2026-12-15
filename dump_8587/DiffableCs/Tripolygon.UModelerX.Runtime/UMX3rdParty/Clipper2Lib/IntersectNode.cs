namespace UMX3rdParty.Clipper2Lib;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct IntersectNode
{
	public readonly Point64 pt; //Field offset: 0x0
	public readonly Active edge1; //Field offset: 0x18
	public readonly Active edge2; //Field offset: 0x20

	public IntersectNode(Point64 pt, Active edge1, Active edge2) { }

}

