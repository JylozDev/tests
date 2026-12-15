namespace Tripolygon.UModelerX.Runtime;

public class UnmarkSmoothingGroupCommand : SmoothingGroupCommand
{

	public UnmarkSmoothingGroupCommand() { }

	public UnmarkSmoothingGroupCommand(RenderableElemIDs inDeselectedElems, int mask) { }

	protected virtual void SetSmoothingMask() { }

}

