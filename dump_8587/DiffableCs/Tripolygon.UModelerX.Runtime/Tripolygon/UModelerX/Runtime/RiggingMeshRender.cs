namespace Tripolygon.UModelerX.Runtime;

public class RiggingMeshRender
{
	public const float radiusRatio = 0,1; //Field offset: 0x0
	private UModelerXEditableMesh modeler; //Field offset: 0x10
	public bool IsFaceRender; //Field offset: 0x18
	public bool IsVertexRender; //Field offset: 0x19
	public bool IsBoneRender; //Field offset: 0x1A
	public bool IsBoneNameRender; //Field offset: 0x1B
	private RiggingBoneTree boneTree; //Field offset: 0x20
	private EdElemSelection edElemSelection; //Field offset: 0x28
	public Transform selectedBone; //Field offset: 0x30
	public Transform symmetricBone; //Field offset: 0x38
	private Vector3[] pyramid; //Field offset: 0x40
	private Int32[] pyramidIndices; //Field offset: 0x48

	public RiggingMeshRender() { }

	public EditorMeshes GetEditorMeshes() { }

	public EdMesh GetEdMesh() { }

	public EdElemSelection GetSelection() { }

	public SourceMesh GetSourceMesh() { }

	public Transform GetTM() { }

	public void Invalidate() { }

	public void Render(Camera camera, IHandles handles, bool applyAnimation, bool backFaceSelect) { }

	private void RenderBone(IHandles handles, Matrix4x4 inverseMatrix, List<RiggingBone> riggingBones, RiggingBone riggingBone, float defaultSize) { }

	public void SetBoneTree(RiggingBoneTree inBoneTree) { }

	public void SetModeler(UModelerXEditableMesh modelerMesh) { }

	public void UpdateOverlayVertexEdMesh(EdElemSelection selection) { }

}

