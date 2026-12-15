namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/UI Document")]
[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
[ExecuteAlways]
[HelpURL("UIE-get-started-with-runtime-ui")]
public sealed class UIDocument : MonoBehaviour
{
	internal enum WorldSpaceSizeMode : int
	{
		Dynamic = 0,
		Fixed = 1,
	}

	internal const string k_RootStyleClassName = "unity-ui-document__root"; //Field offset: 0x0
	internal const string k_VisualElementNameSuffix = "-container"; //Field offset: 0x0
	internal const string k_EditorElementsWarningMessage = "The VisualTreeAsset contains editor-only elements that are incompatible at runtime.
To fix this, remove the editor elements from the VisualTreeAsset."; //Field offset: 0x0
	private const int k_DefaultSortingOrder = 0; //Field offset: 0x0
	private static int s_CurrentUIDocumentCounter; //Field offset: 0x0
	internal static int EnabledDocumentCount; //Field offset: 0x4
	internal readonly int m_UIDocumentCreationIndex; //Field offset: 0x20
	[SerializeField]
	private PanelSettings m_PanelSettings; //Field offset: 0x28
	private PanelSettings m_PreviousPanelSettings; //Field offset: 0x30
	[SerializeField]
	private UIDocument m_ParentUI; //Field offset: 0x38
	private UIDocumentList m_ChildrenContent; //Field offset: 0x40
	private List<UIDocument> m_ChildrenContentCopy; //Field offset: 0x48
	[SerializeField]
	private VisualTreeAsset sourceAsset; //Field offset: 0x50
	private UIDocumentRootElement m_RootVisualElement; //Field offset: 0x58
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private VisualElementFocusRing <focusRing>k__BackingField; //Field offset: 0x60
	internal int softPointerCaptures; //Field offset: 0x68
	private int m_FirstChildInsertIndex; //Field offset: 0x6C
	[SerializeField]
	private float m_SortingOrder; //Field offset: 0x70
	[SerializeField]
	private Position m_Position; //Field offset: 0x74
	[SerializeField]
	private WorldSpaceSizeMode m_WorldSpaceSizeMode; //Field offset: 0x78
	[SerializeField]
	private float m_WorldSpaceWidth; //Field offset: 0x7C
	[SerializeField]
	private float m_WorldSpaceHeight; //Field offset: 0x80
	[SerializeField]
	private PivotReferenceSize m_PivotReferenceSize; //Field offset: 0x84
	[SerializeField]
	private Pivot m_Pivot; //Field offset: 0x88
	[HideInInspector]
	[SerializeField]
	private BoxCollider m_WorldSpaceCollider; //Field offset: 0x90
	private bool m_RootHasWorldTransform; //Field offset: 0x98

	internal RuntimePanel containerPanel
	{
		internal get { } //Length: 123
	}

	internal int firstChildInserIndex
	{
		internal get { } //Length: 4
	}

	internal VisualElementFocusRing focusRing
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool isTransformControlledByGameObject
	{
		internal get { } //Length: 135
	}

	private bool isWorldSpace
	{
		private get { } //Length: 128
	}

	public PanelSettings panelSettings
	{
		 get { } //Length: 7
		 set { } //Length: 716
	}

	public private UIDocument parentUI
	{
		 get { } //Length: 5
		private set { } //Length: 13
	}

	public Pivot pivot
	{
		 get { } //Length: 9
		 set { } //Length: 7
	}

	public PivotReferenceSize pivotReferenceSize
	{
		 get { } //Length: 9
		 set { } //Length: 7
	}

	private float pixelsPerUnit
	{
		private get { } //Length: 43
	}

	public Position position
	{
		 get { } //Length: 6
		 set { } //Length: 16
	}

	public private VisualElement rootVisualElement
	{
		 get { } //Length: 7
		private set { } //Length: 274
	}

	public IRuntimePanel runtimePanel
	{
		 get { } //Length: 7
	}

	public float sortingOrder
	{
		 get { } //Length: 6
		 set { } //Length: 25
	}

	public VisualTreeAsset visualTreeAsset
	{
		 get { } //Length: 7
		 set { } //Length: 37
	}

	public Vector2 worldSpaceSize
	{
		 get { } //Length: 22
		 set { } //Length: 65
	}

	public WorldSpaceSizeMode worldSpaceSizeMode
	{
		 get { } //Length: 6
		 set { } //Length: 16
	}

	private UIDocument() { }

	private void _Enable() { }

	internal void AddChildAndInsertContentToVisualTree(UIDocument child) { }

	private void AddOrRemoveRendererComponent() { }

	private void AddRootVisualElementToTree() { }

	internal void ApplySortingOrder() { }

	private void Awake() { }

	private void ClearTransform() { }

	private void ComputeTransform(Transform transform, out Matrix4x4 matrix) { }

	internal void DoUpdate() { }

	internal static UIDocument FindRootUIDocument(VisualElement element) { }

	private UIDocument FindUIDocumentParent() { }

	internal RuntimePanel get_containerPanel() { }

	internal int get_firstChildInserIndex() { }

	[CompilerGenerated]
	internal VisualElementFocusRing get_focusRing() { }

	internal bool get_isTransformControlledByGameObject() { }

	private bool get_isWorldSpace() { }

	public PanelSettings get_panelSettings() { }

	public UIDocument get_parentUI() { }

	public Pivot get_pivot() { }

	public PivotReferenceSize get_pivotReferenceSize() { }

	private float get_pixelsPerUnit() { }

	public Position get_position() { }

	public VisualElement get_rootVisualElement() { }

	public IRuntimePanel get_runtimePanel() { }

	public float get_sortingOrder() { }

	public VisualTreeAsset get_visualTreeAsset() { }

	public Vector2 get_worldSpaceSize() { }

	public WorldSpaceSizeMode get_worldSpaceSizeMode() { }

	private static Vector2 GetPivotAsPercent(Pivot origin) { }

	private static bool IsValidBounds(in Bounds b) { }

	private void LateUpdate() { }

	private Bounds LocalBoundsFromPivotSource() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnTransformChildrenChanged() { }

	private void OnTransformParentChanged() { }

	private Vector2 PivotOffset() { }

	internal void ReactToHierarchyChanged() { }

	private void RecreateUI() { }

	private void RemoveChild(UIDocument child) { }

	private void RemoveFromHierarchy() { }

	internal void RemoveWorldSpaceCollider() { }

	internal void Reset() { }

	private Bounds SanitizeRendererBounds(Bounds b) { }

	private Matrix4x4 ScaleAndFlipMatrix() { }

	[CompilerGenerated]
	private void set_focusRing(VisualElementFocusRing value) { }

	public void set_panelSettings(PanelSettings value) { }

	private void set_parentUI(UIDocument value) { }

	public void set_pivot(Pivot value) { }

	public void set_pivotReferenceSize(PivotReferenceSize value) { }

	public void set_position(Position value) { }

	private void set_rootVisualElement(VisualElement value) { }

	public void set_sortingOrder(float value) { }

	public void set_visualTreeAsset(VisualTreeAsset value) { }

	public void set_worldSpaceSize(Vector2 value) { }

	public void set_worldSpaceSizeMode(WorldSpaceSizeMode value) { }

	private void SetTransform() { }

	private void SetupFromHierarchy() { }

	internal void SetupPosition() { }

	private void SetupRootClassList() { }

	private void SetupWorldSpaceSize() { }

	private Matrix4x4 TransformToGameObjectMatrix() { }

	private void UpdateIsWorldSpaceRootFlag() { }

	private void UpdateRenderer() { }

	internal void UpdateWorldSpaceCollider(ColliderUpdateMode mode) { }

}

