namespace Tripolygon.UModelerX.Runtime;

public class TransMatrixCommand : UMXModelerCommandBase
{
	[SerializeField]
	public Matrix4x4 TranslateMatrix; //Field offset: 0x58

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public TransMatrixCommand() { }

	public virtual EdBuildHint get_BuildHint() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	private void TransformEdMesh(Matrix4x4 tm) { }

}

