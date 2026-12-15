namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/Event System")]
[DisallowMultipleComponent]
[UGUIHelpURL("EventSystem")]
public class EventSystem : UIBehaviour
{
	private struct UIToolkitOverrideConfigOld
	{
		public EventSystem activeEventSystem; //Field offset: 0x0
		public bool sendEvents; //Field offset: 0x8
		public bool createPanelGameObjectsOnStart; //Field offset: 0x9

	}

	private static List<EventSystem> m_EventSystems; //Field offset: 0x0
	private static readonly Comparison<RaycastResult> s_RaycastComparer; //Field offset: 0x8
	private static Nullable<UIToolkitOverrideConfigOld> s_UIToolkitOverrideConfigOld; //Field offset: 0x10
	private List<BaseInputModule> m_SystemInputModules; //Field offset: 0x20
	private BaseInputModule m_CurrentInputModule; //Field offset: 0x28
	[FormerlySerializedAs("m_Selected")]
	[SerializeField]
	private GameObject m_FirstSelected; //Field offset: 0x30
	[SerializeField]
	private bool m_sendNavigationEvents; //Field offset: 0x38
	[SerializeField]
	private int m_DragThreshold; //Field offset: 0x3C
	private GameObject m_CurrentSelected; //Field offset: 0x40
	private bool m_HasFocus; //Field offset: 0x48
	private bool m_SelectionGuard; //Field offset: 0x49
	private BaseEventData m_DummyData; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private UIToolkitInteroperabilityBridge m_UIToolkitInterop; //Field offset: 0x58

	public bool alreadySelecting
	{
		 get { } //Length: 5
	}

	private BaseEventData baseEventDataCache
	{
		private get { } //Length: 121
	}

	public static EventSystem current
	{
		 get { } //Length: 171
		 set { } //Length: 388
	}

	public BaseInputModule currentInputModule
	{
		 get { } //Length: 5
	}

	public GameObject currentSelectedGameObject
	{
		 get { } //Length: 5
	}

	public GameObject firstSelectedGameObject
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public bool isFocused
	{
		 get { } //Length: 5
	}

	internal bool isOverridingUIToolkitEvents
	{
		internal get { } //Length: 92
	}

	[Obsolete("lastSelectedGameObject is no longer supported")]
	public GameObject lastSelectedGameObject
	{
		 get { } //Length: 3
	}

	public int pixelDragThreshold
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool sendNavigationEvents
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	internal UIToolkitInteroperabilityBridge uiToolkitInterop
	{
		internal get { } //Length: 5
	}

	private static EventSystem() { }

	protected EventSystem() { }

	private void ChangeEventModule(BaseInputModule module) { }

	public bool get_alreadySelecting() { }

	private BaseEventData get_baseEventDataCache() { }

	public static EventSystem get_current() { }

	public BaseInputModule get_currentInputModule() { }

	public GameObject get_currentSelectedGameObject() { }

	public GameObject get_firstSelectedGameObject() { }

	public bool get_isFocused() { }

	internal bool get_isOverridingUIToolkitEvents() { }

	public GameObject get_lastSelectedGameObject() { }

	public int get_pixelDragThreshold() { }

	public bool get_sendNavigationEvents() { }

	internal UIToolkitInteroperabilityBridge get_uiToolkitInterop() { }

	public bool IsPointerOverGameObject(int pointerId) { }

	public bool IsPointerOverGameObject() { }

	protected override void OnApplicationFocus(bool hasFocus) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void RaycastAll(PointerEventData eventData, List<RaycastResult> raycastResults) { }

	private static int RaycastComparer(RaycastResult lhs, RaycastResult rhs) { }

	public static void set_current(EventSystem value) { }

	public void set_firstSelectedGameObject(GameObject value) { }

	public void set_pixelDragThreshold(int value) { }

	public void set_sendNavigationEvents(bool value) { }

	public void SetSelectedGameObject(GameObject selected) { }

	public void SetSelectedGameObject(GameObject selected, BaseEventData pointer) { }

	[Obsolete("Use PanelInputConfiguration component instead.")]
	public static void SetUITookitEventSystemOverride(EventSystem activeEventSystem, bool sendEvents = true, bool createPanelGameObjectsOnStart = true) { }

	protected virtual void Start() { }

	private void TickModules() { }

	public virtual string ToString() { }

	protected override void Update() { }

	public void UpdateModules() { }

}

