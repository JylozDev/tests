namespace Tripolygon.UModelerX.Runtime;

public class RenderableMesh
{
	[CompilerGenerated]
	private static Action OnRenderableMeshUpdated; //Field offset: 0x0
	public static string UMX_MeshOperatedMeshString; //Field offset: 0x8
	[SerializeField]
	private string name; //Field offset: 0x10
	[SerializeField]
	private bool skinnedMesh; //Field offset: 0x18
	[SerializeField]
	private Mesh sharedMesh; //Field offset: 0x20
	[SerializeField]
	private EdBuildVersion buidVersion; //Field offset: 0x28
	private GameObject gameObject; //Field offset: 0x50
	[CompilerGenerated]
	private Transform <transform>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Renderer <MeshRendererInst>k__BackingField; //Field offset: 0x60
	private bool materialsInitialize; //Field offset: 0x68
	private List<Material> rendererMaterials; //Field offset: 0x70

	public static event Action OnRenderableMeshUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 238
		[CompilerGenerated]
		 remove { } //Length: 238
	}

	public bool EnableRenderer
	{
		 set { } //Length: 133
	}

	public bool IsInialize
	{
		 get { } //Length: 142
	}

	public int MaterialCount
	{
		 get { } //Length: 60
	}

	public private Renderer MeshRendererInst
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Mesh SharedMesh
	{
		 get { } //Length: 599
	}

	public bool SkinnedMesh
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public private Transform transform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static RenderableMesh() { }

	public RenderableMesh(UModelerXEditableMesh modelerMesh, string guid) { }

	public RenderableMesh() { }

	[CompilerGenerated]
	public static void add_OnRenderableMeshUpdated(Action value) { }

	public RenderableMesh Clone(RenderableMesh cloned) { }

	public void Destroy(bool bImmediateDestroy) { }

	public void Duplicate(UModelerXEditableMesh destModelerMesh, UModelerXEditableMesh sourceModelerMesh, string destGuid) { }

	private void DuplicateMesh(Mesh sourceSharedMesh) { }

	public bool get_IsInialize() { }

	public int get_MaterialCount() { }

	[CompilerGenerated]
	public Renderer get_MeshRendererInst() { }

	public Mesh get_SharedMesh() { }

	public bool get_SkinnedMesh() { }

	[CompilerGenerated]
	public Transform get_transform() { }

	public int GetSubmeshCount() { }

	public void Init(UModelerXEditableMesh modelerMesh, string guid) { }

	public bool IsValid() { }

	[CompilerGenerated]
	public static void remove_OnRenderableMeshUpdated(Action value) { }

	public void set_EnableRenderer(bool value) { }

	[CompilerGenerated]
	private void set_MeshRendererInst(Renderer value) { }

	public void set_SkinnedMesh(bool value) { }

	[CompilerGenerated]
	private void set_transform(Transform value) { }

	public void SetMaterials(Material[] materials) { }

	public void SetMaterials(List<Material> materials) { }

	public void SetOldRenderableMesh(RenderableMesh source) { }

	public void SetSharedMesh(Mesh inSharedMesh) { }

	public void UpdateMeshRenderer(bool isColliderMode = false) { }

}

