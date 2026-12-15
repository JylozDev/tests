namespace Tripolygon.UModelerX.Runtime;

public class MeshTransferUtil
{
	internal enum TransferElement : int
	{
		Vertex = 0,
		Edge = 1,
		Loop = 2,
		Face = 3,
	}

	internal sealed class TransferLoop : MulticastDelegate
	{

		public TransferLoop(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Color[] colors, BoneWeight[] boneWeights, Int32[] indices, Vector3 barycentric, ref EdLoopHelper targetLoop, AsyncCallback callback, object object) { }

		public override void EndInvoke(ref EdLoopHelper targetLoop, IAsyncResult result) { }

		public override void Invoke(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Color[] colors, BoneWeight[] boneWeights, Int32[] indices, Vector3 barycentric, ref EdLoopHelper targetLoop) { }

	}

	internal enum TransferType : int
	{
		Nearest = 0,
		Interpolate = 1,
	}

	internal sealed class TransferVertex : MulticastDelegate
	{

		public TransferVertex(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Color[] colors, BoneWeight[] boneWeights, Int32[] indices, Vector3 barycentric, ref EdVertexHelper targetVertex, AsyncCallback callback, object object) { }

		public override void EndInvoke(ref EdVertexHelper targetVertex, IAsyncResult result) { }

		public override void Invoke(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Color[] colors, BoneWeight[] boneWeights, Int32[] indices, Vector3 barycentric, ref EdVertexHelper targetVertex) { }

	}


	public MeshTransferUtil() { }

	public static void MeshTransfer(SkinnedMeshRenderer skinnedMeshRenderer, EdMesh targetEdMesh, Matrix4x4 targetTM, TransferVertex transferCallback, float range, bool IsRaycast) { }

	public static void MeshTransferFace(Matrix4x4 sourceToWorld, Mesh sourceMesh, EdMesh targetEdMesh, Matrix4x4 targetToWorld, TransferLoop transferCallback, float range, TransferType transferType) { }

}

