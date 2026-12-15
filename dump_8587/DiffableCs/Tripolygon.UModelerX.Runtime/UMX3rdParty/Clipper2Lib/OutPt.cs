namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
internal class OutPt
{
	public Point64 pt; //Field offset: 0x10
	[Nullable(2)]
	public OutPt next; //Field offset: 0x28
	public OutPt prev; //Field offset: 0x30
	public OutRec outrec; //Field offset: 0x38
	[Nullable(2)]
	public HorzSegment horz; //Field offset: 0x40

	public OutPt(Point64 pt, OutRec outrec) { }

}

