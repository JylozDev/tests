namespace UnityEngine.Splines;

[AddComponentMenu("Splines/Spline Instantiate")]
[ExecuteInEditMode]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.splines@latest/index.html?subfolder=/manual/instantiate-component.html")]
public class SplineInstantiate : SplineComponent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SplineInstantiate, Int32> <>9__123_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <CheckChildrenValidity>b__123_0(SplineInstantiate sInstantiate) { }

	}

	internal struct InstantiableItem
	{
		[HideInInspector]
		[Obsolete("Use Prefab instead.", False)]
		public GameObject prefab; //Field offset: 0x0
		public GameObject Prefab; //Field offset: 0x8
		[HideInInspector]
		[Obsolete("Use Probability instead.", False)]
		public float probability; //Field offset: 0x10
		public float Probability; //Field offset: 0x14

	}

	internal enum Method : int
	{
		InstanceCount = 0,
		SpacingDistance = 1,
		LinearDistance = 2,
	}

	internal enum OffsetSpace : int
	{
		Spline = 0,
		Local = 1,
		World = 2,
		Object = 3,
	}

	internal enum Space : int
	{
		Spline = 0,
		Local = 1,
		World = 2,
	}

	public struct Vector3Offset
	{
		[Flags]
		internal enum Setup : int
		{
			None = 0,
			HasOffset = 1,
			HasCustomSpace = 2,
		}

		public Setup setup; //Field offset: 0x0
		public Vector3 min; //Field offset: 0x4
		public Vector3 max; //Field offset: 0x10
		public bool randomX; //Field offset: 0x1C
		public bool randomY; //Field offset: 0x1D
		public bool randomZ; //Field offset: 0x1E
		public OffsetSpace space; //Field offset: 0x20

		public bool hasCustomSpace
		{
			 get { } //Length: 7
		}

		public bool hasOffset
		{
			 get { } //Length: 6
		}

		internal void CheckCustomSpace(Space instanceSpace) { }

		internal void CheckMinMax() { }

		internal void CheckMinMaxValidity() { }

		public bool get_hasCustomSpace() { }

		public bool get_hasOffset() { }

		internal Vector3 GetNextOffset() { }

	}

	private const string k_HelpUrl = "https://docs.unity3d.com/Packages/com.unity.splines@latest/index.html?subfolder=/manual/instantiate-component.html"; //Field offset: 0x0
	private const string k_InstancesRootName = "root-"; //Field offset: 0x0
	[SerializeField]
	private SplineContainer m_Container; //Field offset: 0x28
	[SerializeField]
	private List<InstantiableItem> m_ItemsToInstantiate; //Field offset: 0x30
	[SerializeField]
	private Method m_Method; //Field offset: 0x38
	[SerializeField]
	private Space m_Space; //Field offset: 0x3C
	[SerializeField]
	private Vector2 m_Spacing; //Field offset: 0x40
	[SerializeField]
	private AlignAxis m_Up; //Field offset: 0x48
	[SerializeField]
	private AlignAxis m_Forward; //Field offset: 0x4C
	[SerializeField]
	private Vector3Offset m_PositionOffset; //Field offset: 0x50
	[SerializeField]
	private Vector3Offset m_RotationOffset; //Field offset: 0x74
	[SerializeField]
	private Vector3Offset m_ScaleOffset; //Field offset: 0x98
	[FormerlySerializedAs("m_Instances")]
	[HideInInspector]
	[SerializeField]
	private List<GameObject> m_DeprecatedInstances; //Field offset: 0xC0
	private GameObject m_InstancesRoot; //Field offset: 0xC8
	private readonly List<GameObject> m_Instances; //Field offset: 0xD0
	private bool m_InstancesCacheDirty; //Field offset: 0xD8
	[SerializeField]
	private bool m_AutoRefresh; //Field offset: 0xD9
	private InstantiableItem m_CurrentItem; //Field offset: 0xE0
	private bool m_SplineDirty; //Field offset: 0xF8
	private float m_MaxProbability; //Field offset: 0xFC
	[SerializeField]
	private int m_Seed; //Field offset: 0x100
	private List<Single> m_TimesCache; //Field offset: 0x108
	private List<Single> m_LengthsCache; //Field offset: 0x110

	[Obsolete("Use Container instead.", False)]
	public SplineContainer container
	{
		 get { } //Length: 5
	}

	public SplineContainer Container
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public Space CoordinateSpace
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[Obsolete("Use ForwardAxis instead.", False)]
	public AlignAxis forwardAxis
	{
		 get { } //Length: 4
	}

	public AlignAxis ForwardAxis
	{
		 get { } //Length: 4
		 set { } //Length: 83
	}

	internal List<GameObject> instances
	{
		internal get { } //Length: 8
	}

	internal GameObject InstancesRoot
	{
		internal get { } //Length: 8
	}

	private Transform instancesRootTransform
	{
		private get { } //Length: 569
	}

	public Method InstantiateMethod
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public InstantiableItem[] itemsToInstantiate
	{
		 get { } //Length: 68
		 set { } //Length: 180
	}

	[Obsolete("Use MaxPositionOffset instead.", False)]
	public Vector3 maxPositionOffset
	{
		 get { } //Length: 19
	}

	public Vector3 MaxPositionOffset
	{
		 get { } //Length: 19
		 set { } //Length: 26
	}

	private float maxProbability
	{
		private get { } //Length: 9
		private set { } //Length: 31
	}

	[Obsolete("Use MaxRotationOffset instead.", False)]
	public Vector3 maxRotationOffset
	{
		 get { } //Length: 25
	}

	public Vector3 MaxRotationOffset
	{
		 get { } //Length: 25
		 set { } //Length: 32
	}

	[Obsolete("Use MaxScaleOffset instead.", False)]
	public Vector3 maxScaleOffset
	{
		 get { } //Length: 25
	}

	public Vector3 MaxScaleOffset
	{
		 get { } //Length: 25
		 set { } //Length: 35
	}

	public float MaxSpacing
	{
		 get { } //Length: 6
		 set { } //Length: 130
	}

	[Obsolete("Use InstantiateMethod instead.", False)]
	public Method method
	{
		 get { } //Length: 4
	}

	[Obsolete("Use MinPositionOffset instead.", False)]
	public Vector3 minPositionOffset
	{
		 get { } //Length: 19
	}

	public Vector3 MinPositionOffset
	{
		 get { } //Length: 19
		 set { } //Length: 26
	}

	[Obsolete("Use MinRotationOffset instead.", False)]
	public Vector3 minRotationOffset
	{
		 get { } //Length: 22
	}

	public Vector3 MinRotationOffset
	{
		 get { } //Length: 22
		 set { } //Length: 29
	}

	[Obsolete("Use MinScaleOffset instead.", False)]
	public Vector3 minScaleOffset
	{
		 get { } //Length: 25
	}

	public Vector3 MinScaleOffset
	{
		 get { } //Length: 25
		 set { } //Length: 35
	}

	public float MinSpacing
	{
		 get { } //Length: 6
		 set { } //Length: 115
	}

	[Obsolete("Use PositionSpace instead.", False)]
	public OffsetSpace positionSpace
	{
		 get { } //Length: 4
	}

	public OffsetSpace PositionSpace
	{
		 get { } //Length: 4
		 set { } //Length: 21
	}

	[Obsolete("Use RotationSpace instead.", False)]
	public OffsetSpace rotationSpace
	{
		 get { } //Length: 7
	}

	public OffsetSpace RotationSpace
	{
		 get { } //Length: 7
		 set { } //Length: 24
	}

	[Obsolete("Use ScaleSpace instead.", False)]
	public OffsetSpace scaleSpace
	{
		 get { } //Length: 7
	}

	public OffsetSpace ScaleSpace
	{
		 get { } //Length: 7
		 set { } //Length: 27
	}

	public int Seed
	{
		 get { } //Length: 7
		 set { } //Length: 14
	}

	[Obsolete("Use CoordinateSpace instead.", False)]
	public Space space
	{
		 get { } //Length: 4
	}

	[Obsolete("Use UpAxis instead.", False)]
	public AlignAxis upAxis
	{
		 get { } //Length: 4
	}

	public AlignAxis UpAxis
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public SplineInstantiate() { }

	private void AssigneNewSeed() { }

	private void CheckChildrenValidity() { }

	public void Clear() { }

	private void ClearDeprecatedInstances() { }

	private void EnsureItemsValidity() { }

	public SplineContainer get_container() { }

	public SplineContainer get_Container() { }

	public Space get_CoordinateSpace() { }

	public AlignAxis get_forwardAxis() { }

	public AlignAxis get_ForwardAxis() { }

	internal List<GameObject> get_instances() { }

	internal GameObject get_InstancesRoot() { }

	private Transform get_instancesRootTransform() { }

	public Method get_InstantiateMethod() { }

	public InstantiableItem[] get_itemsToInstantiate() { }

	public Vector3 get_maxPositionOffset() { }

	public Vector3 get_MaxPositionOffset() { }

	private float get_maxProbability() { }

	public Vector3 get_maxRotationOffset() { }

	public Vector3 get_MaxRotationOffset() { }

	public Vector3 get_maxScaleOffset() { }

	public Vector3 get_MaxScaleOffset() { }

	public float get_MaxSpacing() { }

	public Method get_method() { }

	public Vector3 get_minPositionOffset() { }

	public Vector3 get_MinPositionOffset() { }

	public Vector3 get_minRotationOffset() { }

	public Vector3 get_MinRotationOffset() { }

	public Vector3 get_minScaleOffset() { }

	public Vector3 get_MinScaleOffset() { }

	public float get_MinSpacing() { }

	public OffsetSpace get_positionSpace() { }

	public OffsetSpace get_PositionSpace() { }

	public OffsetSpace get_rotationSpace() { }

	public OffsetSpace get_RotationSpace() { }

	public OffsetSpace get_scaleSpace() { }

	public OffsetSpace get_ScaleSpace() { }

	public int get_Seed() { }

	public Space get_space() { }

	public AlignAxis get_upAxis() { }

	public AlignAxis get_UpAxis() { }

	private void GetCustomSpaceAxis(OffsetSpace space, float3 splineUp, float3 direction, Transform instanceTransform, out float3 customUp, out float3 customForward) { }

	private int GetPrefabIndex() { }

	private void InitContainer() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnSplineChanged(Spline spline, int knotIndex, SplineModification modificationType) { }

	private void OnValidate() { }

	public void Randomize() { }

	public void set_Container(SplineContainer value) { }

	public void set_CoordinateSpace(Space value) { }

	public void set_ForwardAxis(AlignAxis value) { }

	public void set_InstantiateMethod(Method value) { }

	public void set_itemsToInstantiate(InstantiableItem[] value) { }

	public void set_MaxPositionOffset(Vector3 value) { }

	private void set_maxProbability(float value) { }

	public void set_MaxRotationOffset(Vector3 value) { }

	public void set_MaxScaleOffset(Vector3 value) { }

	public void set_MaxSpacing(float value) { }

	public void set_MinPositionOffset(Vector3 value) { }

	public void set_MinRotationOffset(Vector3 value) { }

	public void set_MinScaleOffset(Vector3 value) { }

	public void set_MinSpacing(float value) { }

	public void set_PositionSpace(OffsetSpace value) { }

	public void set_RotationSpace(OffsetSpace value) { }

	public void set_ScaleSpace(OffsetSpace value) { }

	public void set_Seed(int value) { }

	public void set_UpAxis(AlignAxis value) { }

	public void SetDirty() { }

	internal void SetSplineDirty(Spline spline) { }

	private bool SpawnPrefab(int index) { }

	private void TryClearCache() { }

	private void Update() { }

	public void UpdateInstances() { }

	private void ValidateAxis() { }

	private void ValidateSpacing() { }

}

