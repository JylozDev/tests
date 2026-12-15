namespace Tripolygon.UModelerX.Editor.Modelings;

public class SetUVParamCommand : UVParamCommand
{
	[SerializeField]
	public FaceUVParam UVParam; //Field offset: 0x90

	public SetUVParamCommand() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	public void UpdateFaceUVParam(FaceUVParam uvParam, bool isRedoing = false) { }

}

