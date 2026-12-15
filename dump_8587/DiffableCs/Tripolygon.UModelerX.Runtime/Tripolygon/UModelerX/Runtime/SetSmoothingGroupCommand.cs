namespace Tripolygon.UModelerX.Runtime;

public class SetSmoothingGroupCommand : SmoothingGroupCommand
{

	public SetSmoothingGroupCommand() { }

	public SetSmoothingGroupCommand(RenderableElemIDs inSelectedElems, int mask) { }

	protected virtual void SetSmoothingMask() { }

}

