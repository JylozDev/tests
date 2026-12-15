namespace UnityEngine.UIElements;

internal class UIToolkitInteroperabilityBridge
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		public UIToolkitInteroperabilityBridge <>4__this; //Field offset: 0x10
		public BaseRuntimePanel panel; //Field offset: 0x18

		public <>c__DisplayClass38_0() { }

		internal void <RegisterDestroyedAction>b__0() { }

	}

	[Flags]
	internal enum EventHandlerTypes : int
	{
		ScreenOverlay = 1,
		WorldSpace = 2,
	}

	private EventSystem m_EventSystem; //Field offset: 0x10
	private bool m_OverrideUIToolkitEvents; //Field offset: 0x18
	private EventHandlerTypes m_HandlerTypes; //Field offset: 0x1C
	private LayerMask m_WorldPickingLayers; //Field offset: 0x20
	private float m_WorldPickingMaxDistance; //Field offset: 0x24
	private bool m_CreateDefaultPanelComponents; //Field offset: 0x28
	private bool m_Started; //Field offset: 0x29
	private bool m_Enabled; //Field offset: 0x2A
	private bool m_IsTrackingPanels; //Field offset: 0x2B
	private GameObject m_WorldSpaceGo; //Field offset: 0x30
	private readonly HashSet<BaseRuntimePanel> trackedPanels; //Field offset: 0x38
	private readonly Dictionary<BaseRuntimePanel, Action> destroyedActions; //Field offset: 0x40
	private Settings m_InputSettings; //Field offset: 0x48
	private bool m_OldOverrideUIToolkitEvents; //Field offset: 0x68
	private EventHandlerTypes m_OldHandlerTypes; //Field offset: 0x6C
	private bool m_OldCreateDefaultPanelComponents; //Field offset: 0x70
	private bool m_OldDefaultEventCameraIsMainCamera; //Field offset: 0x71
	private long m_OldEventCamerasHash; //Field offset: 0x78
	private List<BaseRuntimePanel> m_PanelsToRemove; //Field offset: 0x80

	public internal bool createDefaultPanelComponents
	{
		 get { } //Length: 5
		internal set { } //Length: 72
	}

	internal EventSystem eventSystem
	{
		internal get { } //Length: 5
		internal set { } //Length: 124
	}

	public internal EventHandlerTypes handlerTypes
	{
		 get { } //Length: 4
		internal set { } //Length: 73
	}

	public internal bool overrideUIToolkitEvents
	{
		 get { } //Length: 5
		internal set { } //Length: 10
	}

	private bool shouldTrackPanels
	{
		private get { } //Length: 26
	}

	public internal int worldPickingLayers
	{
		 get { } //Length: 10
		internal set { } //Length: 29
	}

	public internal float worldPickingMaxDistance
	{
		 get { } //Length: 6
		internal set { } //Length: 6
	}

	public UIToolkitInteroperabilityBridge() { }

	private void Apply(PanelInputConfiguration input) { }

	private void ApplyCameraProperties() { }

	private void ApplyOtherProperties() { }

	private void ApplyOverrideUIToolkitEvents() { }

	private void CreatePanelGameObject(BaseRuntimePanel panel) { }

	private void CreateWorldSpacePanelGameObject() { }

	private void DestroyPanelGameObject(BaseRuntimePanel panel) { }

	private void DestroyWorldSpacePanelGameObject() { }

	public bool get_createDefaultPanelComponents() { }

	internal EventSystem get_eventSystem() { }

	public EventHandlerTypes get_handlerTypes() { }

	public bool get_overrideUIToolkitEvents() { }

	private bool get_shouldTrackPanels() { }

	public int get_worldPickingLayers() { }

	public float get_worldPickingMaxDistance() { }

	public void OnDisable() { }

	public void OnEnable() { }

	private void RegisterDestroyedAction(BaseRuntimePanel panel) { }

	internal void set_createDefaultPanelComponents(bool value) { }

	internal void set_eventSystem(EventSystem value) { }

	internal void set_handlerTypes(EventHandlerTypes value) { }

	internal void set_overrideUIToolkitEvents(bool value) { }

	internal void set_worldPickingLayers(int value) { }

	internal void set_worldPickingMaxDistance(float value) { }

	public void Start() { }

	private void StartTrackingPanel(BaseRuntimePanel panel) { }

	private void StartTrackingUIToolkitPanels() { }

	private void StopTrackingUIToolkitPanels() { }

	public void Update() { }

	private void UpdatePanelGameObject(BaseRuntimePanel panel) { }

	private void UpdatePanelGameObjects() { }

	private void UpdatePanelTracking() { }

}

