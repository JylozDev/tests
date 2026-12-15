namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(2)]
internal class OutRec
{
	public int idx; //Field offset: 0x10
	public OutRec owner; //Field offset: 0x18
	public Active frontEdge; //Field offset: 0x20
	public Active backEdge; //Field offset: 0x28
	public OutPt pts; //Field offset: 0x30
	public PolyPathBase polypath; //Field offset: 0x38
	public Rect64 bounds; //Field offset: 0x40
	[Nullable(1)]
	public Path64 path; //Field offset: 0x60
	public bool isOpen; //Field offset: 0x68
	public List<Int32> splits; //Field offset: 0x70
	public OutRec recursiveSplit; //Field offset: 0x78

	public OutRec() { }

}

