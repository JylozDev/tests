namespace Tripolygon.UModelerX.Editor.Modelings;

public class RemoveFaceColorCommand : FaceColorCommand
{
	[SerializeField]
	public Color32 Color; //Field offset: 0x90

	public RemoveFaceColorCommand() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

}

