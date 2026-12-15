namespace LODGroupQuality;

[DefaultExecutionOrder(-10)]
public class MaterialInstanceProvider : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MaterialIndex, Renderer> <>9__30_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<MaterialIndex, MaterialValue>, Renderer> <>9__40_0; //Field offset: 0x10
		public static Func<MaterialIndex, Renderer> <>9__41_0; //Field offset: 0x18
		public static Func<MaterialIndex, Renderer> <>9__42_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal Renderer <DestroyMaterialInstances>b__40_0(KeyValuePair<MaterialIndex, MaterialValue> x) { }

		internal Renderer <PrepareMaterials>b__30_0(MaterialIndex x) { }

		internal Renderer <SetOriginalMaterialInstances>b__42_0(MaterialIndex x) { }

		internal Renderer <SetOverrideMaterials>b__41_0(MaterialIndex x) { }

	}

	internal struct MaterialIndex : IEquatable<MaterialIndex>
	{
		public Renderer Renderer; //Field offset: 0x0
		public int InRendererIndex; //Field offset: 0x8

		public override bool Equals(MaterialIndex other) { }

		public virtual bool Equals(object obj) { }

		public virtual int GetHashCode() { }

	}

	[IsReadOnly]
	private struct MaterialInstanceKey : IEquatable<MaterialInstanceKey>
	{
		private readonly Material _material; //Field offset: 0x0
		private readonly int _groupIndex; //Field offset: 0x8

		public MaterialInstanceKey(Material material, int groupIndex) { }

		public override bool Equals(MaterialInstanceKey other) { }

		public virtual bool Equals(object obj) { }

		public virtual int GetHashCode() { }

	}

	public struct MaterialValue
	{
		public Material Original; //Field offset: 0x0
		public Material Instance; //Field offset: 0x8

		public void Deconstruct(out Material original, out Material instance) { }

		public static MaterialValue op_Implicit(ValueTuple<Material, Material> t) { }

		public static ValueTuple<Material, Material> op_Implicit(MaterialValue mv) { }

	}

	internal class RendererInstanceGroup
	{
		[CompilerGenerated]
		[SerializeField]
		private List<Renderer> <Renderers>k__BackingField; //Field offset: 0x10

		public private List<Renderer> Renderers
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public RendererInstanceGroup() { }

		[CompilerGenerated]
		public List<Renderer> get_Renderers() { }

		[CompilerGenerated]
		private void set_Renderers(List<Renderer> value) { }

	}

	private static readonly List<Material> _instancedSharedMateriaslBuffer; //Field offset: 0x0
	private static readonly List<Material> _originalSharedMateriaslBuffer; //Field offset: 0x8
	private Action _materialsUpdated; //Field offset: 0x20
	[SerializeField]
	private MaterialInstanceCategory _materialInstanceCategory; //Field offset: 0x28
	[SerializeField]
	private RendererSelectionMode _rendererSelectionMode; //Field offset: 0x2C
	[SerializeField]
	private LODGroup _lodGroup; //Field offset: 0x30
	[SerializeField]
	private List<Renderer> _renderers; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Материалы шарятся только внутри одной группы рендереров")]
	private List<RendererInstanceGroup> _rendererGroups; //Field offset: 0x40
	private bool _isInited; //Field offset: 0x48
	private bool _isOverrideSet; //Field offset: 0x49
	private MaterialsOverride _materialsOverride; //Field offset: 0x50
	private readonly Dictionary<Renderer, Int32> _rendererToGroupIndex; //Field offset: 0x58
	private readonly Dictionary<MaterialIndex, MaterialValue> _perRendererInstances; //Field offset: 0x60
	private readonly Dictionary<MaterialIndex, MaterialInstanceKey> _perRendererInstanceKeys; //Field offset: 0x68
	private readonly HashSet<Renderer> _renderersWithMaterialInstance; //Field offset: 0x70
	private Dictionary<MaterialInstanceKey, ValueTuple`2<Material, Int32>> _perMaterialInstances; //Field offset: 0x78
	private readonly Dictionary<MaterialInstanceKey, Material> _overrideMaterialInstancesByKey; //Field offset: 0x80
	private readonly Dictionary<MaterialIndex, Material> _overrideRendererInstances; //Field offset: 0x88
	private readonly HashSet<Material> _materialInstances; //Field offset: 0x90
	private readonly Dictionary<Renderer, Action`1<Renderer>> _callbacks; //Field offset: 0x98

	public event Action MaterialsUpdated
	{
		 add { } //Length: 172
		 remove { } //Length: 159
	}

	private MaterialStrategy MaterialStrategy
	{
		private get { } //Length: 318
	}

	public RendererSelectionMode RendererSelectionMode
	{
		 get { } //Length: 4
	}

	private static MaterialInstanceProvider() { }

	public MaterialInstanceProvider() { }

	public void add_MaterialsUpdated(Action value) { }

	private void DestroyMaterialInstances() { }

	private void DestroyOverrideMaterialInstances() { }

	private MaterialStrategy get_MaterialStrategy() { }

	public RendererSelectionMode get_RendererSelectionMode() { }

	public void GetMaterials(List<Material> materials) { }

	private Material GetOverrideMaterialInstance(Material material, Renderer renderer) { }

	private void InitOnce(bool shouldNotify = true) { }

	public bool IsManagedMaterialInstance(Material material) { }

	private void Notify() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private void PrepareMaterials(bool shouldNotify = true) { }

	private void PrepareMaterials(KeyCollection<Renderer, Int32> renderers, bool shouldNotify = true) { }

	private void PrepareRendererGroups() { }

	public void remove_MaterialsUpdated(Action value) { }

	private void SetOriginalMaterialInstances() { }

	public void SetOverride(MaterialsOverride materialsOverride) { }

	private void SetOverrideMaterials(MaterialsOverride materialsOverride) { }

	public void Subscribe(Renderer renderer, Action<Renderer> onMaterialInstancesCreated) { }

	public void UnsetOverride(MaterialsOverride materialsOverride) { }

	public void Unsubscribe(Renderer renderer, Action<Renderer> onMaterialInstancesCreated) { }

}

