namespace Tripolygon.UModelerX.Runtime;

public struct ReservedEdgeLoopIDs
{
	public Int32[] edgeIDs; //Field offset: 0x0
	public Int32[] loopIDs; //Field offset: 0x8

	public ReservedEdgeLoopIDs(List<Int32> inEdgeIDs, List<Int32> inLoopIDs) { }

	public ReservedEdgeLoopIDs(Int32[] inEdgeIDs, Int32[] inLoopIDs) { }

	public ReservedEdgeLoopIDs(int num) { }

	public int GetEdgeID(int index) { }

	public int GetLoopID(int index) { }

}

