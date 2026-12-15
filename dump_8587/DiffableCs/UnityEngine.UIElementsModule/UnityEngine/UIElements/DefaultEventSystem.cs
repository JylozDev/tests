namespace UnityEngine.UIElements;

internal class DefaultEventSystem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <.cctor>b__62_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__35
	{
		public static readonly <>c__35<TArg> <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"evtFactory", "delta", "arg"})]
		public static Func<Vector3, ValueTuple`3<Func`4<Vector3, Vector3, TArg, EventBase>, Vector3, TArg>, EventBase> <>9__35_0; //Field offset: 0x0

		private static <>c__35`1() { }

		public <>c__35`1() { }

		internal EventBase <SendPositionBasedEvent>b__35_0(Vector3 p, ValueTuple<Func`4<Vector3, Vector3, TArg, EventBase>, Vector3, TArg> t) { }

	}

	public struct FocusBasedEventSequenceContext : IDisposable
	{
		private DefaultEventSystem es; //Field offset: 0x0

		public FocusBasedEventSequenceContext(DefaultEventSystem es) { }

		public override void Dispose() { }

	}

	private class InputForUIProcessor
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, ValueTuple`3<PointerEvent, Int32, Single>, EventBase> <>9__9_0; //Field offset: 0x8
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, ValueTuple`3<PointerEvent, Int32, Single>, EventBase> <>9__9_1; //Field offset: 0x10
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, ValueTuple`3<PointerEvent, Int32, Single>, EventBase> <>9__9_2; //Field offset: 0x18
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, ValueTuple`3<PointerEvent, Int32, Single>, EventBase> <>9__9_3; //Field offset: 0x20
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"move", "deviceType", "mod"})]
			public static Func<ValueTuple`3<Vector2, NavigationDeviceType, EventModifiers>, EventBase> <>9__10_2; //Field offset: 0x28
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"direction", "deviceType", "mod"})]
			public static Func<ValueTuple`3<Direction, NavigationDeviceType, EventModifiers>, EventBase> <>9__10_3; //Field offset: 0x30
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"deviceType", "mod"})]
			public static Func<ValueTuple`2<NavigationDeviceType, EventModifiers>, EventBase> <>9__10_0; //Field offset: 0x38
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"deviceType", "mod"})]
			public static Func<ValueTuple`2<NavigationDeviceType, EventModifiers>, EventBase> <>9__10_1; //Field offset: 0x40
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "keyCode"})]
			public static Func<ValueTuple`2<EventModifiers, KeyCode>, EventBase> <>9__11_0; //Field offset: 0x48
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "keyCode"})]
			public static Func<ValueTuple`2<EventModifiers, KeyCode>, EventBase> <>9__11_1; //Field offset: 0x50
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "character"})]
			public static Func<ValueTuple`2<EventModifiers, Char>, EventBase> <>9__12_0; //Field offset: 0x58

			private static <>c() { }

			public <>c() { }

			internal EventBase <ProcessKeyEvent>b__11_0(ValueTuple<EventModifiers, KeyCode> t) { }

			internal EventBase <ProcessKeyEvent>b__11_1(ValueTuple<EventModifiers, KeyCode> t) { }

			internal EventBase <ProcessNavigationEvent>b__10_0(ValueTuple<NavigationDeviceType, EventModifiers> t) { }

			internal EventBase <ProcessNavigationEvent>b__10_1(ValueTuple<NavigationDeviceType, EventModifiers> t) { }

			internal EventBase <ProcessNavigationEvent>b__10_2(ValueTuple<Vector2, NavigationDeviceType, EventModifiers> t) { }

			internal EventBase <ProcessNavigationEvent>b__10_3(ValueTuple<Direction, NavigationDeviceType, EventModifiers> t) { }

			internal EventBase <ProcessPointerEvent>b__9_0(Vector3 panelPosition, ValueTuple<PointerEvent, Int32, Single> t) { }

			internal EventBase <ProcessPointerEvent>b__9_1(Vector3 panelPosition, ValueTuple<PointerEvent, Int32, Single> t) { }

			internal EventBase <ProcessPointerEvent>b__9_2(Vector3 panelPosition, ValueTuple<PointerEvent, Int32, Single> t) { }

			internal EventBase <ProcessPointerEvent>b__9_3(Vector3 panelPosition, ValueTuple<PointerEvent, Int32, Single> t) { }

			internal EventBase <ProcessTextInputEvent>b__12_0(ValueTuple<EventModifiers, Char> t) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public IMECompositionEvent compositionEvent; //Field offset: 0x10

			public <>c__DisplayClass14_0() { }

			internal EventBase <ProcessIMECompositionEvent>b__0(int _) { }

		}

		private readonly DefaultEventSystem m_EventSystem; //Field offset: 0x10
		private DiscreteTime m_LastPointerTimestamp; //Field offset: 0x18
		private DiscreteTime m_NextPointerTimestamp; //Field offset: 0x20
		private readonly Queue<Event> m_EventList; //Field offset: 0x28

		public InputForUIProcessor(DefaultEventSystem eventSystem) { }

		[CompilerGenerated]
		private EventBase <ProcessPointerEvent>b__9_4(Vector3 panelPosition, ValueTuple<PointerEvent, Int32, Single> t) { }

		private EventModifiers GetModifiers(EventModifiers eventModifiers) { }

		public bool OnEvent(in Event ev) { }

		private void ProcessCommandEvent(CommandEvent commandEvent) { }

		private void ProcessIMECompositionEvent(IMECompositionEvent compositionEvent) { }

		public void ProcessInputForUIEvents() { }

		private void ProcessKeyEvent(KeyEvent keyEvent) { }

		private void ProcessNavigationEvent(NavigationEvent navigationEvent) { }

		private void ProcessPointerEvent(PointerEvent pointerEvent) { }

		private void ProcessTextInputEvent(TextInputEvent textInputEvent) { }

		public void Reset() { }

	}

	public class LegacyInputProcessor
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<Event, EventBase> <>9__28_0; //Field offset: 0x8
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "scrollDelta"})]
			public static Func<Vector3, Vector3, ValueTuple`2<EventModifiers, Vector2>, EventBase> <>9__28_1; //Field offset: 0x10
			public static Func<Vector3, Vector3, Event, EventBase> <>9__28_2; //Field offset: 0x18
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "targetDisplay"})]
			public static Func<Vector3, Vector3, ValueTuple`2<EventModifiers, Nullable`1<Int32>>, EventBase> <>9__29_0; //Field offset: 0x20
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"button", "clickCount", "modifiers", "targetDisplay"})]
			public static Func<Vector3, Vector3, ValueTuple`4<Int32, Int32, EventModifiers, Nullable`1<Int32>>, EventBase> <>9__29_1; //Field offset: 0x28
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"button", "clickCount", "modifiers", "targetDisplay"})]
			public static Func<Vector3, Vector3, ValueTuple`4<Int32, Int32, EventModifiers, Nullable`1<Int32>>, EventBase> <>9__29_2; //Field offset: 0x30
			public static Func<LegacyInputProcessor, EventBase> <>9__30_0; //Field offset: 0x38
			public static Func<LegacyInputProcessor, EventBase> <>9__30_1; //Field offset: 0x40
			public static Func<LegacyInputProcessor, EventBase> <>9__30_2; //Field offset: 0x48
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"touch", "pointerId", "targetDisplay"})]
			public static Func<Vector3, Vector3, ValueTuple`3<Touch, Int32, Nullable`1<Int32>>, EventBase> <>9__31_0; //Field offset: 0x50
			public static Func<Vector3, Vector3, PenData, EventBase> <>9__32_0; //Field offset: 0x58
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"direction", "modifiers", "input"})]
			public static Func<ValueTuple`3<Direction, EventModifiers, IInput>, EventBase> <>9__39_0; //Field offset: 0x60

			private static <>c() { }

			public <>c() { }

			internal EventBase <ProcessMouseEvents>b__29_0(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<EventModifiers, Nullable`1<Int32>> t) { }

			internal EventBase <ProcessMouseEvents>b__29_1(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<Int32, Int32, EventModifiers, Nullable`1<Int32>> t) { }

			internal EventBase <ProcessMouseEvents>b__29_2(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<Int32, Int32, EventModifiers, Nullable`1<Int32>> t) { }

			internal EventBase <ProcessPenEvents>b__32_0(Vector3 panelPosition, Vector3 panelDelta, PenData _pen) { }

			internal EventBase <ProcessTabEvent>b__39_0(ValueTuple<Direction, EventModifiers, IInput> t) { }

			internal EventBase <ProcessTouchEvents>b__31_0(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<Touch, Int32, Nullable`1<Int32>> t) { }

			internal EventBase <SendIMGUIEvents>b__28_0(Event e) { }

			internal EventBase <SendIMGUIEvents>b__28_1(Vector3 panelPosition, Vector3 _, ValueTuple<EventModifiers, Vector2> t) { }

			internal EventBase <SendIMGUIEvents>b__28_2(Vector3 panelPosition, Vector3 panelDelta, Event evt) { }

			internal EventBase <SendInputEvents>b__30_0(LegacyInputProcessor self) { }

			internal EventBase <SendInputEvents>b__30_1(LegacyInputProcessor self) { }

			internal EventBase <SendInputEvents>b__30_2(LegacyInputProcessor self) { }

		}

		public interface IInput
		{

			public bool anyKey
			{
				 get { } //Length: 0
			}

			public float doubleClickTime
			{
				 get { } //Length: 0
			}

			public int mouseButtonCount
			{
				 get { } //Length: 0
			}

			public Vector3 mousePosition
			{
				 get { } //Length: 0
			}

			public bool mousePresent
			{
				 get { } //Length: 0
			}

			public int touchCount
			{
				 get { } //Length: 0
			}

			public float unscaledTime
			{
				 get { } //Length: 0
			}

			public void ClearLastPenContactEvent() { }

			public bool get_anyKey() { }

			public float get_doubleClickTime() { }

			public int get_mouseButtonCount() { }

			public Vector3 get_mousePosition() { }

			public bool get_mousePresent() { }

			public int get_touchCount() { }

			public float get_unscaledTime() { }

			public float GetAxisRaw(string axis) { }

			public bool GetButtonDown(string button) { }

			public PenData GetLastPenContactEvent() { }

			public bool GetMouseButtonDown(int button) { }

			public bool GetMouseButtonUp(int button) { }

			public Touch GetTouch(int index) { }

		}

		private class Input : IInput
		{

			public override bool anyKey
			{
				 get { } //Length: 7
			}

			public override float doubleClickTime
			{
				 get { } //Length: 31
			}

			public override int mouseButtonCount
			{
				 get { } //Length: 6
			}

			public override Vector3 mousePosition
			{
				 get { } //Length: 44
			}

			public override bool mousePresent
			{
				 get { } //Length: 7
			}

			public override int touchCount
			{
				 get { } //Length: 7
			}

			public override float unscaledTime
			{
				 get { } //Length: 7
			}

			public Input() { }

			public override void ClearLastPenContactEvent() { }

			public override bool get_anyKey() { }

			public override float get_doubleClickTime() { }

			public override int get_mouseButtonCount() { }

			public override Vector3 get_mousePosition() { }

			public override bool get_mousePresent() { }

			public override int get_touchCount() { }

			public override float get_unscaledTime() { }

			public override float GetAxisRaw(string axis) { }

			public override bool GetButtonDown(string button) { }

			public override PenData GetLastPenContactEvent() { }

			public override bool GetMouseButtonDown(int button) { }

			public override bool GetMouseButtonUp(int button) { }

			public override Touch GetTouch(int index) { }

		}

		private class NoInput : IInput
		{

			public override bool anyKey
			{
				 get { } //Length: 3
			}

			public override float doubleClickTime
			{
				 get { } //Length: 9
			}

			public override int mouseButtonCount
			{
				 get { } //Length: 3
			}

			public override Vector3 mousePosition
			{
				 get { } //Length: 12
			}

			public override bool mousePresent
			{
				 get { } //Length: 3
			}

			public override int touchCount
			{
				 get { } //Length: 3
			}

			public override float unscaledTime
			{
				 get { } //Length: 4
			}

			public NoInput() { }

			public override void ClearLastPenContactEvent() { }

			public override bool get_anyKey() { }

			public override float get_doubleClickTime() { }

			public override int get_mouseButtonCount() { }

			public override Vector3 get_mousePosition() { }

			public override bool get_mousePresent() { }

			public override int get_touchCount() { }

			public override float get_unscaledTime() { }

			public override float GetAxisRaw(string axis) { }

			public override bool GetButtonDown(string button) { }

			public override PenData GetLastPenContactEvent() { }

			public override bool GetMouseButtonDown(int button) { }

			public override bool GetMouseButtonUp(int button) { }

			public override Touch GetTouch(int index) { }

		}

		private bool m_SendingTouchEvents; //Field offset: 0x10
		private bool m_SendingPenEvent; //Field offset: 0x11
		private EventModifiers m_CurrentModifiers; //Field offset: 0x14
		private int m_LastMousePressButton; //Field offset: 0x18
		private float m_NextMousePressTime; //Field offset: 0x1C
		private int m_LastMouseClickCount; //Field offset: 0x20
		private Vector2 m_LastMousePosition; //Field offset: 0x24
		private bool m_MouseProcessedAtLeastOnce; //Field offset: 0x2C
		private Dictionary<Int32, Int32> m_TouchFingerIdToFingerIndex; //Field offset: 0x30
		private int m_TouchNextFingerIndex; //Field offset: 0x38
		private IInput m_Input; //Field offset: 0x40
		private readonly Event m_Event; //Field offset: 0x48
		private readonly DefaultEventSystem m_EventSystem; //Field offset: 0x50
		private int m_ConsecutiveMoveCount; //Field offset: 0x58
		private Vector2 m_LastMoveVector; //Field offset: 0x5C
		private float m_PrevActionTime; //Field offset: 0x64
		private bool m_IsMoveFromKeyboard; //Field offset: 0x68

		public IInput input
		{
			 get { } //Length: 63
		}

		private EventModifiers m_CurrentPointerModifiers
		{
			private get { } //Length: 7
		}

		public LegacyInputProcessor(DefaultEventSystem eventSystem) { }

		public IInput get_input() { }

		private EventModifiers get_m_CurrentPointerModifiers() { }

		public IInput GetDefaultInput() { }

		private Vector2 GetRawMoveVector() { }

		private static EventBase MakePenEvent(PenData pen, EventModifiers modifiers, int targetDisplay) { }

		private static EventBase MakeTouchEvent(Touch touch, int pointerId, EventModifiers modifiers, int targetDisplay) { }

		public void ProcessLegacyInputEvents() { }

		private void ProcessMouseEvents() { }

		private bool ProcessPenEvents() { }

		private void ProcessTabEvent(Event e, EventModifiers modifiers) { }

		private bool ProcessTouchEvents() { }

		private void SendIMGUIEvents() { }

		private void SendInputEvents() { }

		private bool ShouldSendMoveFromInput() { }

	}

	internal enum UpdateMode : int
	{
		Always = 0,
		IgnoreIfAppNotFocused = 1,
	}

	internal static Func<Boolean> IsEditorRemoteConnected; //Field offset: 0x0
	private static readonly Vector3 s_InvalidPanelCoordinates; //Field offset: 0x8
	private RuntimePanel m_FocusedPanel; //Field offset: 0x10
	private RuntimePanel m_PreviousFocusedPanel; //Field offset: 0x18
	private Focusable m_PreviousFocusedElement; //Field offset: 0x20
	private int m_UpdateFrameCount; //Field offset: 0x28
	private LegacyInputProcessor m_LegacyInputProcessor; //Field offset: 0x30
	private InputForUIProcessor m_InputForUIProcessor; //Field offset: 0x38
	private bool m_IsInputReady; //Field offset: 0x40
	private bool m_UseInputForUI; //Field offset: 0x41
	private bool m_IsInputForUIActive; //Field offset: 0x42
	private IScreenRaycaster m_Raycaster; //Field offset: 0x48
	private readonly PhysicsDocumentPicker m_WorldSpacePicker; //Field offset: 0x50
	private readonly ScreenOverlayPanelPicker m_ScreenOverlayPicker; //Field offset: 0x58
	public float worldSpaceMaxDistance; //Field offset: 0x60
	public int worldSpaceLayers; //Field offset: 0x64
	internal bool verbose; //Field offset: 0x68
	internal bool logToGameScreen; //Field offset: 0x69
	private Label m_LogLabel; //Field offset: 0x70
	private List<String> m_LogLines; //Field offset: 0x78

	public RuntimePanel focusedPanel
	{
		 get { } //Length: 5
		 set { } //Length: 81
	}

	private InputForUIProcessor inputForUIProcessor
	{
		private get { } //Length: 110
	}

	private bool isAppFocused
	{
		private get { } //Length: 64
	}

	internal bool isInputReady
	{
		internal set { } //Length: 515
	}

	internal LegacyInputProcessor legacyInputProcessor
	{
		internal get { } //Length: 110
	}

	public IScreenRaycaster raycaster
	{
		 get { } //Length: 106
		 set { } //Length: 13
	}

	private static DefaultEventSystem() { }

	public DefaultEventSystem() { }

	internal void FindTargetAtPosition(Vector2 mousePosition, Vector2 delta, int pointerId, Nullable<Int32> targetDisplay, out VisualElement target, out RuntimePanel targetPanel, out Vector3 targetPanelPosition, out VisualElement elementUnderPointer, out Camera camera) { }

	internal void FindTargetAtRay(Ray worldRay, float maxDistance, int pointerId, out VisualElement target, out RuntimePanel targetPanel, out Vector3 targetPanelPosition, out VisualElement elementUnderPointer) { }

	internal FocusBasedEventSequenceContext FocusBasedEventSequence() { }

	public RuntimePanel get_focusedPanel() { }

	private InputForUIProcessor get_inputForUIProcessor() { }

	private bool get_isAppFocused() { }

	internal LegacyInputProcessor get_legacyInputProcessor() { }

	public IScreenRaycaster get_raycaster() { }

	private Vector3 GetPanelPosition(VisualElement pickedElement, UIDocument document, Ray worldRay) { }

	private void InitInputProcessor() { }

	private void Log(object o) { }

	private void LogToGameScreen(string s) { }

	private void LogWarning(object o) { }

	internal void OnFocusEvent(RuntimePanel panel, FocusEvent evt) { }

	private void RemoveInputProcessor() { }

	internal void SendFocusBasedEvent(Func<TArg, EventBase> evtFactory, TArg arg) { }

	internal void SendPositionBasedEvent(Vector3 mousePosition, Vector3 delta, int pointerId, Nullable<Int32> targetDisplay, Func<Vector3, Vector3, TArg, EventBase> evtFactory, TArg arg, bool deselectIfNoTarget = false) { }

	internal void SendPositionBasedEvent(Vector3 mousePosition, Vector3 delta, int pointerId, Nullable<Int32> targetDisplay, Func<Vector3, TArg, EventBase> evtFactory, TArg arg, bool deselectIfNoTarget = false) { }

	internal void SendRayBasedEvent(Ray worldRay, float maxDistance, int pointerId, Func<Vector3, TArg, EventBase> evtFactory, TArg arg, bool deselectIfNoTarget = false) { }

	public void set_focusedPanel(RuntimePanel value) { }

	internal void set_isInputReady(bool value) { }

	public void set_raycaster(IScreenRaycaster value) { }

	private bool ShouldIgnoreEventsOnAppNotFocused() { }

	public void Update(UpdateMode updateMode = 0) { }

	private void UpdateFocusedPanel(RuntimePanel runtimePanel) { }

	private void UpdateWorldSpacePointers() { }

}

