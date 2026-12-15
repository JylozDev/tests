namespace Tripolygon.UModelerX.Editor.Modelings;

public class SetFaceColorCommand : FaceColorCommand
{
	[SerializeField]
	public Color32 Color; //Field offset: 0x90

	public SetFaceColorCommand() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

}

