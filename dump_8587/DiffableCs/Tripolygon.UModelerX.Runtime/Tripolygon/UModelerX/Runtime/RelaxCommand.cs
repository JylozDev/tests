namespace Tripolygon.UModelerX.Runtime;

public class RelaxCommand : BrushCommand
{
	private Dictionary<Int32, Vector3> newVertexIDs; //Field offset: 0x78

	public RelaxCommand() { }

	public RelaxCommand(AnimationCurve fallOff) { }

	protected virtual bool ProcessBrush(EdMesh edMesh, Int32[] newVertices, Single[] newStrengths) { }

}

