namespace Tripolygon.UModelerX.Runtime;

public class SmoothCommand : BrushCommand
{

	public SmoothCommand() { }

	public SmoothCommand(AnimationCurve fallOff) { }

	protected virtual bool ProcessBrush(EdMesh edMesh, Int32[] newVertices, Single[] newStrengths) { }

	public static void SmoothVertex(Int32[] newVertices, Single[] newStrengths, EdMesh edMesh) { }

}

