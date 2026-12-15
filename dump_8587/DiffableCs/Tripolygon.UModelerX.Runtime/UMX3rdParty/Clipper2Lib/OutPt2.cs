namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(2)]
public class OutPt2
{
	public OutPt2 next; //Field offset: 0x10
	public OutPt2 prev; //Field offset: 0x18
	public Point64 pt; //Field offset: 0x20
	public int ownerIdx; //Field offset: 0x38
	public List<OutPt2> edge; //Field offset: 0x40

	public OutPt2(Point64 pt) { }

}

