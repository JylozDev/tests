namespace Tripolygon.UModelerX.Runtime;

public class UVBoundaryTracker : UMXTracker
{
	private HashSet<Int32> islandLoopIDs; //Field offset: 0x28

	public UVBoundaryTracker(EdMesh inEdMesh, int inUVID, int UVIslandID) { }

	protected virtual bool StepNext() { }

}

