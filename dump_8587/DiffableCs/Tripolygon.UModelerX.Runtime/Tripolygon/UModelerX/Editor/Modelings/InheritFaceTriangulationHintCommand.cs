namespace Tripolygon.UModelerX.Editor.Modelings;

public class InheritFaceTriangulationHintCommand : FaceTriangulationCommand
{
	[SerializeField]
	public List<TriangulationHint> TriangulationHints; //Field offset: 0x90

	public InheritFaceTriangulationHintCommand() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

}

