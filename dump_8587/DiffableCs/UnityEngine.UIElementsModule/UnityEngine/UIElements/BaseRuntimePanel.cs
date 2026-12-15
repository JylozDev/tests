namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule", "UnityEditor.VectorGraphicsModule"})]
internal abstract class BaseRuntimePanel : Panel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Vector3 <.cctor>b__51_0(Vector2 p) { }

	}

	private static int s_CurrentRuntimePanelCounter; //Field offset: 0x0
	internal static readonly Func<Vector2, Vector3> DefaultScreenToPanelSpace; //Field offset: 0x8
	private GameObject m_SelectableGameObject; //Field offset: 0x1E0
	internal readonly int m_RuntimePanelCreationIndex; //Field offset: 0x1E8
	private float m_SortingPriority; //Field offset: 0x1EC
	internal int resolvedSortingIndex; //Field offset: 0x1F0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action destroyed; //Field offset: 0x1F8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action drawsInCamerasChanged; //Field offset: 0x200
	private bool m_DrawsInCameras; //Field offset: 0x208
	private float m_PixelsPerUnit; //Field offset: 0x20C
	internal RenderTexture targetTexture; //Field offset: 0x210
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <targetDisplay>k__BackingField; //Field offset: 0x218
	private Func<Vector2, Vector3> m_ScreenToPanelSpace; //Field offset: 0x220

	public event Action destroyed
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event Action drawsInCamerasChanged
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal bool drawsInCameras
	{
		internal get { } //Length: 10
		internal set { } //Length: 125
	}

	internal float pixelsPerUnit
	{
		internal get { } //Length: 11
		internal set { } //Length: 9
	}

	internal int screenRenderingHeight
	{
		internal get { } //Length: 233
	}

	internal int screenRenderingWidth
	{
		internal get { } //Length: 233
	}

	public Func<Vector2, Vector3> screenToPanelSpace
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	public override GameObject selectableGameObject
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public float sortingPriority
	{
		 get { } //Length: 9
		 set { } //Length: 140
	}

	internal int targetDisplay
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	private static BaseRuntimePanel() { }

	protected BaseRuntimePanel(ScriptableObject ownerObject, EventDispatcher dispatcher = null) { }

	[CompilerGenerated]
	public void add_destroyed(Action value) { }

	[CompilerGenerated]
	internal void add_drawsInCamerasChanged(Action value) { }

	private void AssignPanelToComponents(BaseRuntimePanel panel) { }

	protected virtual void Dispose(bool disposing) { }

	internal bool get_drawsInCameras() { }

	internal float get_pixelsPerUnit() { }

	internal int get_screenRenderingHeight() { }

	internal int get_screenRenderingWidth() { }

	public Func<Vector2, Vector3> get_screenToPanelSpace() { }

	public override GameObject get_selectableGameObject() { }

	public float get_sortingPriority() { }

	[CompilerGenerated]
	internal int get_targetDisplay() { }

	internal static int getScreenRenderingHeight(int display) { }

	internal static int getScreenRenderingWidth(int display) { }

	private void InvokeDrawsInCamerasChanged() { }

	internal void PointerEntersPanel(int pointerId, Vector3 position) { }

	internal void PointerLeavesPanel(int pointerId) { }

	[CompilerGenerated]
	public void remove_destroyed(Action value) { }

	[CompilerGenerated]
	internal void remove_drawsInCamerasChanged(Action value) { }

	public virtual void Render() { }

	internal Vector3 ScreenToPanel(Vector2 screen) { }

	internal bool ScreenToPanel(Vector2 screenPosition, Vector2 screenDelta, out Vector3 panelPosition, bool allowOutside = false) { }

	internal void set_drawsInCameras(bool value) { }

	internal void set_pixelsPerUnit(float value) { }

	public void set_screenToPanelSpace(Func<Vector2, Vector3> value) { }

	public override void set_selectableGameObject(GameObject value) { }

	public void set_sortingPriority(float value) { }

	[CompilerGenerated]
	internal void set_targetDisplay(int value) { }

	internal override void Update() { }

}

