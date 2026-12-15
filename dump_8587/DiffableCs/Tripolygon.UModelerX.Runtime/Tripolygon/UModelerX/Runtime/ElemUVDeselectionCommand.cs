namespace Tripolygon.UModelerX.Runtime;

[Obsolete("Selection - Substract 사용")]
public class ElemUVDeselectionCommand : ElemSelectionCommand
{

	public ElemUVDeselectionCommand() { }

	public ElemUVDeselectionCommand(RenderableElemIDs inDeselectedElems) { }

	private void Deselect() { }

	private void DeselectEdges(Int32[] edgeIDs) { }

	private void DeselectFaces(Int32[] faceIDs) { }

	private void DeselectUVs(Int32[] uvIDs) { }

	private void DeselectVertices(Int32[] vertexIDs) { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

