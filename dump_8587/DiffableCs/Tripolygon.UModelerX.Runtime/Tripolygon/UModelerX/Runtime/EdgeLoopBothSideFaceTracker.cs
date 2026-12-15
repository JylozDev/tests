namespace Tripolygon.UModelerX.Runtime;

public class EdgeLoopBothSideFaceTracker : UMXTracker
{
	private int lastVID; //Field offset: 0x28
	private readonly int hubFaceID; //Field offset: 0x2C
	private byte stepDir; //Field offset: 0x30

	public EdgeLoopBothSideFaceTracker(EdMesh inEdMesh, int inEdgeID) { }

	private bool CanStepNext(int inLastVID) { }

	protected virtual bool StepNext() { }

}

