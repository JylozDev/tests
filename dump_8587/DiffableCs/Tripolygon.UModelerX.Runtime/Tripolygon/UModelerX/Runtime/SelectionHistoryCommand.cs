namespace Tripolygon.UModelerX.Runtime;

public class SelectionHistoryCommand : HistoryCommand
{
	[SerializeField]
	public SelectionSnapshot BeforeState; //Field offset: 0x20

	public SelectionHistoryCommand() { }

	public override void Undo(TexturePaintData data) { }

}

