namespace Game.Global.SkinCenter.View;

public class WeaponMaterialView : MonoBehaviour, ISharedMaterialsProvider
{
	[CompilerGenerated]
	[HideInInspector]
	[SerializeField]
	private List<Renderer> <RenderersToSkin>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[HideInInspector]
	[SerializeField]
	private List<Int32> <MaterialApplyIndices>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private MaterialInstanceProvider _materialsInstanceProvider; //Field offset: 0x30
	private readonly List<Material> _materialInstances; //Field offset: 0x38
	private readonly List<Material> _skinMaterials; //Field offset: 0x40
	private MaterialsOverride _materialsOverride; //Field offset: 0x48
	[CompilerGenerated]
	private Action MaterialsUpdated; //Field offset: 0x50

	public override event Action MaterialsUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 431
	}

	public private List<Int32> MaterialApplyIndices
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<Renderer> RenderersToSkin
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public WeaponMaterialView() { }

	[CompilerGenerated]
	public override void add_MaterialsUpdated(Action value) { }

	private void ApplyMaterialsOverride() { }

	private void DestroyMaterialInstances() { }

	private void EnsureCapacity(List<T> list, int count) { }

	[CompilerGenerated]
	public List<Int32> get_MaterialApplyIndices() { }

	[CompilerGenerated]
	public List<Renderer> get_RenderersToSkin() { }

	public override List<Material> GetMaterials() { }

	private Range GetRange(int index) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void PutMaterial(Material material, int index, out Material materialInstance) { }

	private void ReapplyMaterials() { }

	[CompilerGenerated]
	public override void remove_MaterialsUpdated(Action value) { }

	[CompilerGenerated]
	private void set_MaterialApplyIndices(List<Int32> value) { }

	[CompilerGenerated]
	private void set_RenderersToSkin(List<Renderer> value) { }

	public void SetSkinMaterial(Material material, int index) { }

	private void SetSkinMaterialStraightforward(Material material, int index) { }

	private void SetSkinMaterialViaMaterialInstanceProvider(Material material, int index) { }

	public void UnsetSkinMaterials() { }

}

