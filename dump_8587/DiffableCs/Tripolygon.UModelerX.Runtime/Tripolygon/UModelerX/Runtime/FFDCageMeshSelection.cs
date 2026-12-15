namespace Tripolygon.UModelerX.Runtime;

public class FFDCageMeshSelection : EdElemSelection
{
	private FFDCageMesh cageMesh; //Field offset: 0xF0

	public FFDCageMeshSelection(FFDCageMesh inCageMesh) { }

	public virtual EdMesh GetEdMesh() { }

}

