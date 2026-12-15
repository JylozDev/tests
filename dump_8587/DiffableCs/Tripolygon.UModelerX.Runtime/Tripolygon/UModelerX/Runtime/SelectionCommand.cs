namespace Tripolygon.UModelerX.Runtime;

public class SelectionCommand : SelectionHistoryCommand
{
	[SerializeField]
	private SelectionSnapshot afterState; //Field offset: 0x28

	public SelectionCommand(int layerId, string channel, SelectionSnapshot beforeState, SelectionSnapshot afterState) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

}

