namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(2)]
internal class HorzSegment
{
	public OutPt leftOp; //Field offset: 0x10
	public OutPt rightOp; //Field offset: 0x18
	public bool leftToRight; //Field offset: 0x20

	[NullableContext(1)]
	public HorzSegment(OutPt op) { }

}

