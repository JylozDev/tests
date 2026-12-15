namespace Tripolygon.UModelerX.Runtime;

public abstract class UMXCurveMeshCommandBase : UMXCommand, ICommandPrefabModel
{
	[SerializeField]
	private UModelerXCurveMesh curveMeshComponent; //Field offset: 0x30
	[SerializeField]
	private int curveComponentInstanceID; //Field offset: 0x38
	[SerializeField]
	private int sceneHandleIndex; //Field offset: 0x3C

	[ValidationNotNull]
	public UModelerXCurveMesh CurveMeshComponent
	{
		 get { } //Length: 187
		 set { } //Length: 210
	}

	protected UMXCurveMeshCommandBase() { }

	public UModelerXCurveMesh get_CurveMeshComponent() { }

	public UModelerXCurveMesh GetCurveMeshComponent() { }

	protected virtual void OnPostExecute(UMXCommandContext commandContext) { }

	internal virtual void OnPostUndo() { }

	protected virtual void OnPreExecute() { }

	protected virtual void OnPreUndo() { }

	private void PreUndoRedo() { }

	public void set_CurveMeshComponent(UModelerXCurveMesh value) { }

	private override int Tripolygon.UModelerX.Runtime.ICommandPrefabModel.GetSceneHandleIndex() { }

}

