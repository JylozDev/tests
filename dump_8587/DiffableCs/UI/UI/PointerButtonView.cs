namespace UI;

public class PointerButtonView : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
	private const float _clickDelay = 0,2; //Field offset: 0x0
	private const float _clickTime = 0,2; //Field offset: 0x0
	[SerializeField]
	private bool _isPlayHoverSound; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsTouch>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private bool <IsClicked>k__BackingField; //Field offset: 0x22
	[CompilerGenerated]
	private bool <IsClickedEvent>k__BackingField; //Field offset: 0x23
	[CompilerGenerated]
	private int <ClickCount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private Vector2 <PressPosition>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Vector3 <WorldPressPosition>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Vector2 <CursorPosition>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private Vector3 <WorldCursorPosition>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private InputButton <InputButton>k__BackingField; //Field offset: 0x50
	private bool _isConsumed; //Field offset: 0x54
	private bool _isHover; //Field offset: 0x55
	protected bool _isInteractable; //Field offset: 0x56
	protected float _startPointerDownTime; //Field offset: 0x58
	protected InputButton _pointerDownInputButton; //Field offset: 0x5C
	private float _pointerHoverTime; //Field offset: 0x60
	private float _lastClickTime; //Field offset: 0x64
	private GameObject _clickedObject; //Field offset: 0x68
	[CompilerGenerated]
	private InputButton <FirstClickButton>k__BackingField; //Field offset: 0x70

	public private int ClickCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Vector2 CursorPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private InputButton FirstClickButton
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public float HoverTime
	{
		 get { } //Length: 27
	}

	public private InputButton InputButton
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsClicked
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsClickedEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsHover
	{
		 get { } //Length: 14
	}

	public private bool IsTouch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Vector2 PressPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public float TimePressed
	{
		 get { } //Length: 27
	}

	public private Vector3 WorldCursorPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Vector3 WorldPressPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public PointerButtonView() { }

	public bool Consume() { }

	[CompilerGenerated]
	public int get_ClickCount() { }

	[CompilerGenerated]
	public Vector2 get_CursorPosition() { }

	[CompilerGenerated]
	public InputButton get_FirstClickButton() { }

	public float get_HoverTime() { }

	[CompilerGenerated]
	public InputButton get_InputButton() { }

	[CompilerGenerated]
	public bool get_IsClicked() { }

	[CompilerGenerated]
	public bool get_IsClickedEvent() { }

	public bool get_IsHover() { }

	[CompilerGenerated]
	public bool get_IsTouch() { }

	[CompilerGenerated]
	public Vector2 get_PressPosition() { }

	public float get_TimePressed() { }

	[CompilerGenerated]
	public Vector3 get_WorldCursorPosition() { }

	[CompilerGenerated]
	public Vector3 get_WorldPressPosition() { }

	public bool NeedWaitForClick(int clickCount) { }

	private void OnDisable() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerMove(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public void ResetClicked() { }

	[CompilerGenerated]
	private void set_ClickCount(int value) { }

	[CompilerGenerated]
	private void set_CursorPosition(Vector2 value) { }

	[CompilerGenerated]
	private void set_FirstClickButton(InputButton value) { }

	[CompilerGenerated]
	private void set_InputButton(InputButton value) { }

	[CompilerGenerated]
	private void set_IsClicked(bool value) { }

	[CompilerGenerated]
	private void set_IsClickedEvent(bool value) { }

	[CompilerGenerated]
	private void set_IsTouch(bool value) { }

	[CompilerGenerated]
	private void set_PressPosition(Vector2 value) { }

	[CompilerGenerated]
	private void set_WorldCursorPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_WorldPressPosition(Vector3 value) { }

	private void SetCursorPosition(PointerEventData eventData) { }

	public void SetInteractable(bool isInteractable) { }

	private void StartHover() { }

}

