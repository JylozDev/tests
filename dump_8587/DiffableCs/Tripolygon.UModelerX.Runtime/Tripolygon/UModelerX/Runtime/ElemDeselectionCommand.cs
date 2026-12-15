namespace Tripolygon.UModelerX.Runtime;

public class ElemDeselectionCommand : ElemSelectionCommand
{

	public ElemDeselectionCommand() { }

	public ElemDeselectionCommand(RenderableElemIDs inDeselectedElems) { }

	private void Deselect() { }

	private void DeselectEdges(Int32[] edgeIDs) { }

	private void DeselectFaces(Int32[] faceIDs) { }

	private void DeselectVertices(Int32[] vertexIDs) { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

