namespace Tripolygon.UModelerX.Editor.Modelings;

public class MarkSharpEdgeCommand : EdgeFlagCommand
{
	[SerializeField]
	public bool isMarkSharpEdge; //Field offset: 0x90

	public MarkSharpEdgeCommand() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

}

