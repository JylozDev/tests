namespace Tripolygon.UModelerX.Runtime;

public class ArraySelection : EdElemSelection
{
	private LinearArrayPickingMesh pickingMesh; //Field offset: 0xF0

	public ArraySelection(LinearArrayPickingMesh inPickingMesh) { }

	public virtual EdMesh GetEdMesh() { }

}

