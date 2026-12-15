namespace Tripolygon.UModelerX.Runtime;

public class MarkSmoothingGroupCommand : SmoothingGroupCommand
{

	public MarkSmoothingGroupCommand() { }

	public MarkSmoothingGroupCommand(RenderableElemIDs inSelectedElems, int mask) { }

	protected virtual void SetSmoothingMask() { }

}

