namespace Tripolygon.UModelerX.Runtime;

public class MoveBrushCommand : BrushCommand
{
	private Vector3 translate; //Field offset: 0x78

	public MoveBrushCommand() { }

	public MoveBrushCommand(AnimationCurve fallOff) { }

	protected virtual bool ProcessBrush(EdMesh edMesh, Int32[] newVertices, Single[] newStrengths) { }

	public void Translation(Vector3 translate) { }

}

