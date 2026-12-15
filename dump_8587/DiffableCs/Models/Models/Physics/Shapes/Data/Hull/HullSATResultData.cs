namespace Models.Physics.Shapes.Data.Hull;

public struct HullSATResultData
{
	public HullSeparateAxisType SeparateAxisType; //Field offset: 0x0
	public HullSATFaceQueryResultData Face1; //Field offset: 0x4
	public HullSATFaceQueryResultData Face2; //Field offset: 0xC
	public HullSATEdgeQueryResultData Edge; //Field offset: 0x14

}

