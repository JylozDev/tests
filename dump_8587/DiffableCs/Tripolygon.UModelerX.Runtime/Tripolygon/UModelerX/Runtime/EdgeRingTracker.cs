namespace Tripolygon.UModelerX.Runtime;

public class EdgeRingTracker : UMXTracker
{
	private readonly int initFaceID; //Field offset: 0x28
	private int currentFaceID; //Field offset: 0x2C
	private int prevFaceID; //Field offset: 0x30
	private byte stepDir; //Field offset: 0x34

	public EdgeRingTracker(EdMesh inEdMesh, int inEdgeID) { }

	protected virtual bool StepNext() { }

}

