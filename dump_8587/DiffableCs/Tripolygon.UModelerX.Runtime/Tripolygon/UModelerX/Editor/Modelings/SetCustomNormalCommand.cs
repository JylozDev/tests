namespace Tripolygon.UModelerX.Editor.Modelings;

public class SetCustomNormalCommand : CustomNormalCommand
{
	[SerializeField]
	public Vector3 FaceNormal; //Field offset: 0x90

	public SetCustomNormalCommand() { }

	private void InitailizeNormalLoops() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public void UpdateCustomNormalRotation(Vector3 faceNormal, Quaternion normalRotation) { }

}

