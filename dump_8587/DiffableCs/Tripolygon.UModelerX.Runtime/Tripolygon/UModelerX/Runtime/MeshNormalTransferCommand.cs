namespace Tripolygon.UModelerX.Runtime;

public class MeshNormalTransferCommand : MeshTransferCommand
{
	private static float angleEpsilon; //Field offset: 0x0
	[SerializeField]
	private EdLoopNormal[] backupLoopNormals; //Field offset: 0xA8
	[SerializeField]
	private EdLoopNormal[] transLoopNormals; //Field offset: 0xB0
	private Vector3[] meshCacheNormals; //Field offset: 0xB8

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public virtual EdBuildHint MarkHint
	{
		 get { } //Length: 3
	}

	protected virtual TransferLoop transferLoop
	{
		 get { } //Length: 103
	}

	private static MeshNormalTransferCommand() { }

	public MeshNormalTransferCommand(Mesh inMesh, Matrix4x4 inLocalToWorldMatrix, float inRange, bool inIsRaycast) { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	public virtual EdBuildHint get_MarkHint() { }

	protected virtual TransferLoop get_transferLoop() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public virtual void RestoreData() { }

	private void TransferNormal(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Color[] colors, BoneWeight[] boneWeights, Int32[] indices, Vector3 barycentric, ref EdLoopHelper targetLoop) { }

}

