namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Pointer (1))]
public abstract class PointerEventBase : EventBase<T>, IPointerEvent, IPointerEventInternal, IPointerOrMouseEvent
{
	private const float k_DefaultButtonPressure = 0,5; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <displayIndex>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private IMouseEvent <compatibilityMouseEvent>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Vector2 <radiusVariance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Vector2 <radius>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PenStatus <penStatus>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <twist>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <tangentialPressure>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <pressure>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <clickCount>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <deltaTime>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Vector3 <deltaPosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Vector3 <localPosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Vector3 <position>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <pressedButtons>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <button>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <isPrimary>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <pointerType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <pointerId>k__BackingField; //Field offset: 0x0
	private Vector2 m_Tilt; //Field offset: 0x0
	private bool m_TiltNeeded; //Field offset: 0x0
	private float m_AzimuthAngle; //Field offset: 0x0
	private float m_AltitudeAngle; //Field offset: 0x0
	private bool m_AzimuthNeedsConversion; //Field offset: 0x0
	private bool m_AltitudeNeedsConversion; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <recomputeTopElementUnderPointer>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Nullable<Ray> <panelRay>k__BackingField; //Field offset: 0x0

	public override bool actionKey
	{
		 get { } //Length: 99
	}

	public override float altitudeAngle
	{
		 get { } //Length: 128
		 set { } //Length: 10
	}

	public override bool altKey
	{
		 get { } //Length: 13
	}

	public override float azimuthAngle
	{
		 get { } //Length: 274
		 set { } //Length: 10
	}

	public override int button
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override int clickCount
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override bool commandKey
	{
		 get { } //Length: 13
	}

	internal IMouseEvent compatibilityMouseEvent
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public override bool ctrlKey
	{
		 get { } //Length: 13
	}

	public internal virtual IEventHandler currentTarget
	{
		 get { } //Length: 25
		internal set { } //Length: 279
	}

	public override Vector3 deltaPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public override float deltaTime
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	internal int displayIndex
	{
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public override bool isPrimary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override Vector3 localPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public override EventModifiers modifiers
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal Nullable<Ray> panelRay
	{
		[CompilerGenerated]
		internal get { } //Length: 36
		[CompilerGenerated]
		internal set { } //Length: 33
	}

	public override PenStatus penStatus
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override int pointerId
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override string pointerType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public override Vector3 position
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public override int pressedButtons
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override float pressure
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public override Vector2 radius
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override Vector2 radiusVariance
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool recomputeTopElementUnderPointer
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public override bool shiftKey
	{
		 get { } //Length: 13
	}

	public override float tangentialPressure
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public override Vector2 tilt
	{
		 get { } //Length: 371
		 set { } //Length: 9
	}

	public override float twist
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 155
	}

	private override IMouseEvent UnityEngine.UIElements.IPointerEventInternal.compatibilityMouseEvent
	{
		private get { } //Length: 8
	}

	private override Vector3 UnityEngine.UIElements.IPointerOrMouseEvent.deltaPosition
	{
		private set { } //Length: 22
	}

	private override Nullable<Ray> UnityEngine.UIElements.IPointerOrMouseEvent.panelRay
	{
		private get { } //Length: 36
	}

	protected PointerEventBase`1() { }

	private static Vector2 AzimuthAndAlitutudeToTilt(float altitude, float azimuth) { }

	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	public override bool get_actionKey() { }

	public override float get_altitudeAngle() { }

	public override bool get_altKey() { }

	public override float get_azimuthAngle() { }

	[CompilerGenerated]
	public override int get_button() { }

	[CompilerGenerated]
	public override int get_clickCount() { }

	public override bool get_commandKey() { }

	[CompilerGenerated]
	internal IMouseEvent get_compatibilityMouseEvent() { }

	public override bool get_ctrlKey() { }

	public virtual IEventHandler get_currentTarget() { }

	[CompilerGenerated]
	public override Vector3 get_deltaPosition() { }

	[CompilerGenerated]
	public override float get_deltaTime() { }

	[CompilerGenerated]
	public override bool get_isPrimary() { }

	[CompilerGenerated]
	public override Vector3 get_localPosition() { }

	[CompilerGenerated]
	public override EventModifiers get_modifiers() { }

	[CompilerGenerated]
	internal Nullable<Ray> get_panelRay() { }

	[CompilerGenerated]
	public override PenStatus get_penStatus() { }

	[CompilerGenerated]
	public override int get_pointerId() { }

	[CompilerGenerated]
	public override string get_pointerType() { }

	[CompilerGenerated]
	public override Vector3 get_position() { }

	[CompilerGenerated]
	public override int get_pressedButtons() { }

	[CompilerGenerated]
	public override float get_pressure() { }

	[CompilerGenerated]
	public override Vector2 get_radius() { }

	[CompilerGenerated]
	public override Vector2 get_radiusVariance() { }

	[CompilerGenerated]
	internal bool get_recomputeTopElementUnderPointer() { }

	public override bool get_shiftKey() { }

	[CompilerGenerated]
	public override float get_tangentialPressure() { }

	public override Vector2 get_tilt() { }

	[CompilerGenerated]
	public override float get_twist() { }

	internal static T GetPooled(EventType eventType, Vector3 mousePosition, Vector2 delta, int button, int clickCount, EventModifiers modifiers, int displayIndex) { }

	internal static T GetPooled(Touch touch, int pointerId, EventModifiers modifiers, int displayIndex) { }

	internal static T GetPooled(PenData pen, EventModifiers modifiers, int displayIndex) { }

	internal static T GetPooled(PointerEvent pointerEvent, Vector3 position, int pointerId, float deltaTime) { }

	internal static T GetPooled(IPointerEvent triggerEvent, Vector2 position, int pointerId) { }

	public static T GetPooled(Event systemEvent) { }

	public static T GetPooled(IPointerEvent triggerEvent) { }

	internal override IMouseEvent GetPooledCompatibilityMouseEvent() { }

	protected virtual void Init() { }

	private static bool IsMouse(Event systemEvent) { }

	private static bool IsTouch(Event systemEvent) { }

	private void LocalInit() { }

	protected private virtual void PostDispatch(IPanel panel) { }

	protected private virtual void PreDispatch(IPanel panel) { }

	protected void set_altitudeAngle(float value) { }

	protected void set_azimuthAngle(float value) { }

	[CompilerGenerated]
	protected void set_button(int value) { }

	[CompilerGenerated]
	protected void set_clickCount(int value) { }

	[CompilerGenerated]
	internal void set_compatibilityMouseEvent(IMouseEvent value) { }

	internal virtual void set_currentTarget(IEventHandler value) { }

	[CompilerGenerated]
	protected void set_deltaPosition(Vector3 value) { }

	[CompilerGenerated]
	protected void set_deltaTime(float value) { }

	[CompilerGenerated]
	internal void set_displayIndex(int value) { }

	[CompilerGenerated]
	protected void set_isPrimary(bool value) { }

	[CompilerGenerated]
	protected void set_localPosition(Vector3 value) { }

	[CompilerGenerated]
	protected void set_modifiers(EventModifiers value) { }

	[CompilerGenerated]
	internal void set_panelRay(Nullable<Ray> value) { }

	[CompilerGenerated]
	protected void set_penStatus(PenStatus value) { }

	[CompilerGenerated]
	protected void set_pointerId(int value) { }

	[CompilerGenerated]
	protected void set_pointerType(string value) { }

	[CompilerGenerated]
	protected void set_position(Vector3 value) { }

	[CompilerGenerated]
	protected void set_pressedButtons(int value) { }

	[CompilerGenerated]
	protected void set_pressure(float value) { }

	[CompilerGenerated]
	protected void set_radius(Vector2 value) { }

	[CompilerGenerated]
	protected void set_radiusVariance(Vector2 value) { }

	[CompilerGenerated]
	internal void set_recomputeTopElementUnderPointer(bool value) { }

	[CompilerGenerated]
	protected void set_tangentialPressure(float value) { }

	protected void set_tilt(Vector2 value) { }

	[CompilerGenerated]
	protected void set_twist(float value) { }

	private static float TiltToAltitude(Vector2 tilt) { }

	private static float TiltToAzimuth(Vector2 tilt) { }

	private override IMouseEvent UnityEngine.UIElements.IPointerEventInternal.get_compatibilityMouseEvent() { }

	private override Nullable<Ray> UnityEngine.UIElements.IPointerOrMouseEvent.get_panelRay() { }

	private override void UnityEngine.UIElements.IPointerOrMouseEvent.set_deltaPosition(Vector3 value) { }

}

