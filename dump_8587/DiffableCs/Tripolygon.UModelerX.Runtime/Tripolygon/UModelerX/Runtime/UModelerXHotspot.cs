namespace Tripolygon.UModelerX.Runtime;

[CreateAssetMenu(fileName = "UModelerXHotspot", menuName = "UModeler X/Hotspot Layout", order = 500)]
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class UModelerXHotspot : ScriptableObject, IEditorObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HotspotLayout, Boolean> <>9__29_0; //Field offset: 0x8
		public static Func<HotspotLayout, String> <>9__29_1; //Field offset: 0x10
		public static Func<HotspotLayout, Boolean> <>9__30_0; //Field offset: 0x18
		public static Func<KeyValuePair`2<HotspotLayout, Single>, Single> <>9__38_0; //Field offset: 0x20
		public static Func<KeyValuePair`2<HotspotLayout, Single>, Single> <>9__39_0; //Field offset: 0x28
		public static Func<KeyValuePair`2<HotspotLayout, Single>, Single> <>9__40_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <GetNamedHotspots>b__30_0(HotspotLayout a) { }

		internal bool <GetNamedHotspotsString>b__29_0(HotspotLayout a) { }

		internal string <GetNamedHotspotsString>b__29_1(HotspotLayout a) { }

		internal float <GetOptimalHotspotData>b__38_0(KeyValuePair<HotspotLayout, Single> a) { }

		internal float <GetOptimalHotspotData>b__39_0(KeyValuePair<HotspotLayout, Single> a) { }

		internal float <GetOptimalHotspotData>b__40_0(KeyValuePair<HotspotLayout, Single> a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public int hotspotIndex; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal bool <FindHotspotByIndex>b__0(HotspotLayout a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public string layoutName; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		internal bool <FindHotspotByName>b__0(HotspotLayout a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public float optimalPriority; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		internal bool <GetOptimalHotspotData>b__1(KeyValuePair<HotspotLayout, Single> a) { }

	}

	internal enum EHostspotElementType : int
	{
		None = 0,
		UV = 1,
		Hotspot = 2,
	}

	[HideInInspector]
	[SerializeField]
	public int HotspotIndexing; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	public string HotspotLabel; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	public int SelectedHotspotLayout; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	public float DefaultMagnification; //Field offset: 0x2C
	[HideInInspector]
	[SerializeField]
	public List<HotspotLayout> hotspotLayouts; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	public Texture2D previewTexture; //Field offset: 0x38
	[CompilerGenerated]
	private EventHandler ModifiedHotspotLayout; //Field offset: 0x40
	private bool updateChecker; //Field offset: 0x48
	private string guid; //Field offset: 0x50
	private string _currentEditor; //Field offset: 0x58

	public event EventHandler ModifiedHotspotLayout
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	private override string Tripolygon.UModelerX.Runtime.IEditorObject.CurrentEditor
	{
		private get { } //Length: 5
		private set { } //Length: 13
	}

	private override string Tripolygon.UModelerX.Runtime.IEditorObject.GUID
	{
		private get { } //Length: 145
	}

	private override bool Tripolygon.UModelerX.Runtime.IEditorObject.IsEnabled
	{
		private get { } //Length: 76
	}

	public UModelerXHotspot() { }

	[CompilerGenerated]
	public void add_ModifiedHotspotLayout(EventHandler value) { }

	public HotspotLayout FindHotspotByIndex(int hotspotIndex) { }

	public HotspotLayout FindHotspotByName(string layoutName) { }

	public HotspotLayout[] GetNamedHotspots() { }

	public String[] GetNamedHotspotsString() { }

	public HotspotLayout GetOptimalHotspotData(EdMesh edMesh, int faceID, out Rotation allowRotation) { }

	public HotspotLayout GetOptimalHotspotData(AABB uvAABB, List<Vector2> planeUV, List<Vector3> planePos, Dictionary<Int32, Int32> outlineIndices, PlaneEx planeNormal, out Rotation allowRotation) { }

	public HotspotLayout GetOptimalHotspotData(EdMesh edMesh, IEnumerable<Int32> faceIDs, out Rotation allowRotation) { }

	public HotspotLayout GetSelectedHotspotLayout() { }

	public override void OnEnterEditor() { }

	public override void OnExitEditor() { }

	public override void OnInitialize() { }

	[CompilerGenerated]
	public void remove_ModifiedHotspotLayout(EventHandler value) { }

	internal void RemoveHotspotData(int hotspotIndex) { }

	internal void RemoveHotspotData(HotspotLayout backupData) { }

	internal void SetHotspotData(HotspotLayout backupData) { }

	public void SetSelectedHotspotLayout(int newIndex) { }

	private override string Tripolygon.UModelerX.Runtime.IEditorObject.get_CurrentEditor() { }

	private override string Tripolygon.UModelerX.Runtime.IEditorObject.get_GUID() { }

	private override bool Tripolygon.UModelerX.Runtime.IEditorObject.get_IsEnabled() { }

	private override GameObject Tripolygon.UModelerX.Runtime.IEditorObject.GetGameObject() { }

	private override int Tripolygon.UModelerX.Runtime.IEditorObject.GetInstanceID() { }

	private override Transform Tripolygon.UModelerX.Runtime.IEditorObject.GetTransform() { }

	private override bool Tripolygon.UModelerX.Runtime.IEditorObject.IsCheckActivate() { }

	private override void Tripolygon.UModelerX.Runtime.IEditorObject.set_CurrentEditor(string value) { }

	public void UpdateHotspotLayout() { }

}

