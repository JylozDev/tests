namespace Game.Global.SkinCenter.Customization.Views;

public class CharacterCustomizationView : MonoBehaviour, ISharedRendererProvider
{
	private class KeychainCharacterView
	{
		[CompilerGenerated]
		[SerializeField]
		private LODGroup <LODGroup>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer[] <Keychains>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer[] <KeychainRingRenderer>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer[] <KeychainChainRenderer>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		[SerializeField]
		private MeshFilter[] <KeychainFilters>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		[SerializeField]
		private MeshFilter[] <KeychainRings>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		[SerializeField]
		private MeshFilter[] <KeychainChains>k__BackingField; //Field offset: 0x40

		public private MeshRenderer[] KeychainChainRenderer
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshFilter[] KeychainChains
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshFilter[] KeychainFilters
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshRenderer[] KeychainRingRenderer
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshFilter[] KeychainRings
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshRenderer[] Keychains
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private LODGroup LODGroup
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public KeychainCharacterView() { }

		[CompilerGenerated]
		public MeshRenderer[] get_KeychainChainRenderer() { }

		[CompilerGenerated]
		public MeshFilter[] get_KeychainChains() { }

		[CompilerGenerated]
		public MeshFilter[] get_KeychainFilters() { }

		[CompilerGenerated]
		public MeshRenderer[] get_KeychainRingRenderer() { }

		[CompilerGenerated]
		public MeshFilter[] get_KeychainRings() { }

		[CompilerGenerated]
		public MeshRenderer[] get_Keychains() { }

		[CompilerGenerated]
		public LODGroup get_LODGroup() { }

		[CompilerGenerated]
		private void set_KeychainChainRenderer(MeshRenderer[] value) { }

		[CompilerGenerated]
		private void set_KeychainChains(MeshFilter[] value) { }

		[CompilerGenerated]
		private void set_KeychainFilters(MeshFilter[] value) { }

		[CompilerGenerated]
		private void set_KeychainRingRenderer(MeshRenderer[] value) { }

		[CompilerGenerated]
		private void set_KeychainRings(MeshFilter[] value) { }

		[CompilerGenerated]
		private void set_Keychains(MeshRenderer[] value) { }

		[CompilerGenerated]
		private void set_LODGroup(LODGroup value) { }

	}

	private class LodCharacterView
	{
		[SerializeField]
		private MeshRenderer _beard; //Field offset: 0x10
		[SerializeField]
		private MeshFilter _beardFilter; //Field offset: 0x18
		[SerializeField]
		private SkinnedMeshRenderer _beardSkinned; //Field offset: 0x20
		[SerializeField]
		private SkinnedMeshRenderer _brows; //Field offset: 0x28
		[SerializeField]
		private SkinnedMeshRenderer _eyelashes; //Field offset: 0x30
		[CompilerGenerated]
		[SerializeField]
		private SkinnedMeshRenderer <Body>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer <Hair>k__BackingField; //Field offset: 0x40
		[CompilerGenerated]
		[SerializeField]
		private MeshFilter <HairFilter>k__BackingField; //Field offset: 0x48
		[CompilerGenerated]
		[SerializeField]
		private SkinnedMeshRenderer <Bald>k__BackingField; //Field offset: 0x50
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer <BaldRenderer>k__BackingField; //Field offset: 0x58
		[CompilerGenerated]
		[SerializeField]
		private MeshFilter <BaldFilter>k__BackingField; //Field offset: 0x60
		[CompilerGenerated]
		[SerializeField]
		private SkinnedMeshRenderer <Bristle>k__BackingField; //Field offset: 0x68
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer <BristleRenderer>k__BackingField; //Field offset: 0x70
		[CompilerGenerated]
		[SerializeField]
		private MeshFilter <BristleFilter>k__BackingField; //Field offset: 0x78
		[CompilerGenerated]
		[SerializeField]
		private SkinnedMeshRenderer <Head>k__BackingField; //Field offset: 0x80
		[CompilerGenerated]
		[SerializeField]
		private SkinnedMeshRenderer <BagStrap>k__BackingField; //Field offset: 0x88
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer <Bag>k__BackingField; //Field offset: 0x90
		[CompilerGenerated]
		[SerializeField]
		private MeshFilter <BagFilter>k__BackingField; //Field offset: 0x98
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer <Mask>k__BackingField; //Field offset: 0xA0
		[CompilerGenerated]
		[SerializeField]
		private MeshFilter <MaskFilter>k__BackingField; //Field offset: 0xA8
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer[] <BagCharmRings>k__BackingField; //Field offset: 0xB0
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer[] <BagCharmChainFirstBones>k__BackingField; //Field offset: 0xB8
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer[] <BagCharmSecondBones>k__BackingField; //Field offset: 0xC0

		public private MeshRenderer Bag
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 19
		}

		public private MeshRenderer[] BagCharmChainFirstBones
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 19
		}

		public private MeshRenderer[] BagCharmRings
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 19
		}

		public private MeshRenderer[] BagCharmSecondBones
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 19
		}

		public private MeshFilter BagFilter
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 19
		}

		public private SkinnedMeshRenderer BagStrap
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 19
		}

		public private SkinnedMeshRenderer Bald
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshFilter BaldFilter
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshRenderer BaldRenderer
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private SkinnedMeshRenderer Body
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private SkinnedMeshRenderer Bristle
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshFilter BristleFilter
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshRenderer BristleRenderer
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshRenderer Hair
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshFilter HairFilter
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private SkinnedMeshRenderer Head
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public private MeshRenderer Mask
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 19
		}

		public private MeshFilter MaskFilter
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 19
		}

		public LodCharacterView() { }

		[CompilerGenerated]
		public MeshRenderer get_Bag() { }

		[CompilerGenerated]
		public MeshRenderer[] get_BagCharmChainFirstBones() { }

		[CompilerGenerated]
		public MeshRenderer[] get_BagCharmRings() { }

		[CompilerGenerated]
		public MeshRenderer[] get_BagCharmSecondBones() { }

		[CompilerGenerated]
		public MeshFilter get_BagFilter() { }

		[CompilerGenerated]
		public SkinnedMeshRenderer get_BagStrap() { }

		[CompilerGenerated]
		public SkinnedMeshRenderer get_Bald() { }

		[CompilerGenerated]
		public MeshFilter get_BaldFilter() { }

		[CompilerGenerated]
		public MeshRenderer get_BaldRenderer() { }

		[CompilerGenerated]
		public SkinnedMeshRenderer get_Body() { }

		[CompilerGenerated]
		public SkinnedMeshRenderer get_Bristle() { }

		[CompilerGenerated]
		public MeshFilter get_BristleFilter() { }

		[CompilerGenerated]
		public MeshRenderer get_BristleRenderer() { }

		[CompilerGenerated]
		public MeshRenderer get_Hair() { }

		[CompilerGenerated]
		public MeshFilter get_HairFilter() { }

		[CompilerGenerated]
		public SkinnedMeshRenderer get_Head() { }

		[CompilerGenerated]
		public MeshRenderer get_Mask() { }

		[CompilerGenerated]
		public MeshFilter get_MaskFilter() { }

		public void GetNotShadowCastRenderers(List<Renderer> renderers) { }

		public void GetShadowCastRenderers(List<Renderer> renderers) { }

		[CompilerGenerated]
		private void set_Bag(MeshRenderer value) { }

		[CompilerGenerated]
		private void set_BagCharmChainFirstBones(MeshRenderer[] value) { }

		[CompilerGenerated]
		private void set_BagCharmRings(MeshRenderer[] value) { }

		[CompilerGenerated]
		private void set_BagCharmSecondBones(MeshRenderer[] value) { }

		[CompilerGenerated]
		private void set_BagFilter(MeshFilter value) { }

		[CompilerGenerated]
		private void set_BagStrap(SkinnedMeshRenderer value) { }

		[CompilerGenerated]
		private void set_Bald(SkinnedMeshRenderer value) { }

		[CompilerGenerated]
		private void set_BaldFilter(MeshFilter value) { }

		[CompilerGenerated]
		private void set_BaldRenderer(MeshRenderer value) { }

		[CompilerGenerated]
		private void set_Body(SkinnedMeshRenderer value) { }

		[CompilerGenerated]
		private void set_Bristle(SkinnedMeshRenderer value) { }

		[CompilerGenerated]
		private void set_BristleFilter(MeshFilter value) { }

		[CompilerGenerated]
		private void set_BristleRenderer(MeshRenderer value) { }

		[CompilerGenerated]
		private void set_Hair(MeshRenderer value) { }

		[CompilerGenerated]
		private void set_HairFilter(MeshFilter value) { }

		[CompilerGenerated]
		private void set_Head(SkinnedMeshRenderer value) { }

		[CompilerGenerated]
		private void set_Mask(MeshRenderer value) { }

		[CompilerGenerated]
		private void set_MaskFilter(MeshFilter value) { }

		public bool TryGetBeard(out MeshRenderer beard, out MeshFilter beardFilter) { }

		public bool TryGetBeardSkinned(out SkinnedMeshRenderer beardSkinned) { }

		public bool TryGetBrows(out SkinnedMeshRenderer brows) { }

		public bool TryGetEyelashes(out SkinnedMeshRenderer eyelashes) { }

	}

	internal enum MaskTransparentMaterialMode : int
	{
		Ordinal = 0,
		RenderQueue2998 = 1,
	}

	private static List<Renderer> _renderers; //Field offset: 0x0
	private static List<Material> _emptyMaterials; //Field offset: 0x8
	[SerializeField]
	private LodCharacterView[] _lods; //Field offset: 0x20
	[SerializeField]
	private KeychainCharacterView _keychain; //Field offset: 0x28
	[SerializeField]
	private FaceRigControlView _faceRigControlView; //Field offset: 0x30
	[SerializeField]
	private BagStrapRigControlView _bagStrapRigControlView; //Field offset: 0x38
	[SerializeField]
	private Transform _bagPlaceholder; //Field offset: 0x40
	[SerializeField]
	private Transform _keychainPlaceholder; //Field offset: 0x48
	[SerializeField]
	private Transform _maskPlaceholder; //Field offset: 0x50
	[SerializeField]
	private bool _debugIsMan; //Field offset: 0x58
	[Header("Material special rules")]
	[SerializeField]
	private MaskTransparentMaterialMode _maskTransparentMaterialMode; //Field offset: 0x5C
	[Header("Optional")]
	[SerializeField]
	private LODGroup _lodGroup; //Field offset: 0x60
	private Material _bagMaterialInstance; //Field offset: 0x68
	private Material _strapMaterialInstance; //Field offset: 0x70
	private Material _browsMaterialInstance; //Field offset: 0x78
	private Material[] _beardMaterialInstances; //Field offset: 0x80
	private Material[] _bodyMaterialInstances; //Field offset: 0x88
	private Material[] _hairMaterialInstances; //Field offset: 0x90
	private Material _baldMaterialInstance; //Field offset: 0x98
	private Material _bristleMaterialInstance; //Field offset: 0xA0
	private Material _headMaterialInstance; //Field offset: 0xA8
	private Material[] _keychainMaterialInstances; //Field offset: 0xB0
	private Material[] _maskMaterialInstances; //Field offset: 0xB8
	private Material _keychainRingMaterialInstances; //Field offset: 0xC0
	private Material _keychainChainMaterialInstances; //Field offset: 0xC8
	private CustomizationColorModel _customizationColorModel; //Field offset: 0xD0
	private CharacterCustomizationViewModel _model; //Field offset: 0xD8
	private float _bodyWaterSoakingLevel; //Field offset: 0xE0
	private float _headWaterSoakingLevel; //Field offset: 0xE4
	private float _bodyDirtyingLevel; //Field offset: 0xE8
	private float _constrictionProgress; //Field offset: 0xEC
	private Vector3 _constrictionPosition; //Field offset: 0xF0
	private Vector3 _constrictionNormal; //Field offset: 0xFC
	private bool _boundsCombined; //Field offset: 0x108
	private Int32[] _fallbackIndices; //Field offset: 0x110
	[CompilerGenerated]
	private Action OnCustomize; //Field offset: 0x118
	[CompilerGenerated]
	private Action OnDecustomize; //Field offset: 0x120
	[CompilerGenerated]
	private bool <IsCustomized>k__BackingField; //Field offset: 0x128
	private Material _lastBaldMaterial; //Field offset: 0x130
	private Material _lastBristleMaterial; //Field offset: 0x138
	private Material[] _lastBeardMaterials; //Field offset: 0x140
	private Material[] _lastBodyMaterials; //Field offset: 0x148
	private Material[] _lastHairMaterials; //Field offset: 0x150
	private Material _lastHeadMaterial; //Field offset: 0x158
	private Material _lastBrowsMaterial; //Field offset: 0x160
	private Material _lastBagMaterial; //Field offset: 0x168
	private Material _lastStrapMaterial; //Field offset: 0x170
	private Material[] _lastMaskMaterials; //Field offset: 0x178
	private Material[] _lastKeychainMaterials; //Field offset: 0x180
	private Material _lastKeychainChainMaterial; //Field offset: 0x188
	private Material _lastKeychainRingMaterial; //Field offset: 0x190
	private CharacterMaterialTuner _characterMaterialTuner; //Field offset: 0x198

	public event Action OnCustomize
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action OnDecustomize
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public private bool IsCustomized
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private CharacterMaterialTuner Tuner
	{
		private get { } //Length: 260
	}

	private static CharacterCustomizationView() { }

	public CharacterCustomizationView() { }

	[CompilerGenerated]
	public void add_OnCustomize(Action value) { }

	[CompilerGenerated]
	public void add_OnDecustomize(Action value) { }

	public void ChangeLightProbesMode(LightProbeUsage lightProbeUsage) { }

	public void Customize(CharacterCustomizationViewModel characterCustomizationViewModel, CustomizationColorModel customizationColorModel) { }

	public void Decustomize() { }

	private void DestroyInstanceAndNullifyReference(MaterialStrategy materialStrategy, ref Material instance, ref Material reference) { }

	private void DestroyInstanceAndNullifyReference(MaterialStrategy materialStrategy, ref Material[] instances, ref Material[] references) { }

	private void EncapsulateBounds(ref Bounds combinedBoundsWorld, SkinnedMeshRenderer skinnedMeshRenderer) { }

	[CompilerGenerated]
	public bool get_IsCustomized() { }

	private CharacterMaterialTuner get_Tuner() { }

	public void GetMaterials(List<Material> materials) { }

	public void GetNotShadowCastRenderers(List<Renderer> renderers) { }

	public void GetRenderers(List<Renderer> renderers) { }

	public override List<Renderer> GetRenderers() { }

	public void GetShadowCastRenderers(List<Renderer> renderers) { }

	private ReadOnlySpan<Int32> MapIndices() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void remove_OnCustomize(Action value) { }

	[CompilerGenerated]
	public void remove_OnDecustomize(Action value) { }

	[CompilerGenerated]
	private void set_IsCustomized(bool value) { }

	private void SetConstrictionFloat(int propertyId, float value) { }

	private void SetConstrictionVector(int propertyId, Vector3 value) { }

	public void SetDirtyingLevel(float dirtyingLevel) { }

	private void SetLocalBounds(Bounds combinedBoundsWorld, SkinnedMeshRenderer skinnedMeshRenderer) { }

	private static void SetSharedMeshWithBuffer(SkinnedMeshRenderer renderer, Mesh mesh) { }

	public void SetSoakingLevel(float bodyWaterSoakingLevel, float headWaterSoakingLevel) { }

	public void SetToMaterials(Action<Material> action) { }

	private void UpdateBag(ReadOnlySpan<Int32> lodIndices) { }

	private void UpdateBeard(ReadOnlySpan<Int32> lodIndices) { }

	private void UpdateBeardMaterial(ref Material material, ref Material lastOriginalMaterial, Material originalMaterial) { }

	private void UpdateBody(ReadOnlySpan<Int32> lodIndices) { }

	private void UpdateBrowsMaterial(ref Material material, ref Material lastOriginalMaterial, Material originalMaterial) { }

	public void UpdateConstrict(Vector3 constrictionPosition, Vector3 constrictionNormal, float constrictionProgress, bool force) { }

	private void UpdateHair(ReadOnlySpan<Int32> lodIndices) { }

	private void UpdateHairMaterial(ref Material material, ref Material lastOriginalMaterial, Material originalMaterial) { }

	private void UpdateHead(ReadOnlySpan<Int32> lodIndices) { }

	private void UpdateHeadMaterial(Material material, Texture makeupTexture, Texture markTexture, Texture markNormalMap, Texture marksMaskMap) { }

	private void UpdateKeychain() { }

	private void UpdateMask(ReadOnlySpan<Int32> lodIndices) { }

	private static void UpdateMaterial(MaterialStrategy strategy, ref Material material, ref Material lastOriginalMaterial, Material originalMaterial) { }

	private void UpdateMesh(MeshFilter[] mesh, Mesh[] originalMesh) { }

	private void UpdateSkinMaterial(MaterialStrategy strategy, ref Material material, ref Material lastOriginalMaterial, Material originalMaterial, Texture2D tattooTexture, int tattooGrade) { }

	private void UpdateSkinnedMeshBounds() { }

}

