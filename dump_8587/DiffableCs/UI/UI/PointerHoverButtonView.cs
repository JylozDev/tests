namespace UI;

public class PointerHoverButtonView : MonoBehaviour, IPointerMoveHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private bool _isTouch; //Field offset: 0x20
	[CompilerGenerated]
	private Vector2 <HoverPosition>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private bool <IsHover>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private bool <IsTouch>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	private bool <IsClickedEvent>k__BackingField; //Field offset: 0x2E

	public private Vector2 HoverPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private bool IsClickedEvent
	{
		[CompilerGenerated]
		 get { } //Length: 1241
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsHover
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsTouch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public PointerHoverButtonView() { }

	[CompilerGenerated]
	public Vector2 get_HoverPosition() { }

	[CompilerGenerated]
	public bool get_IsClickedEvent() { }

	[CompilerGenerated]
	public bool get_IsHover() { }

	[CompilerGenerated]
	public bool get_IsTouch() { }

	private void OnDisable() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerMove(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public void ResetClickEvent() { }

	[CompilerGenerated]
	private void set_HoverPosition(Vector2 value) { }

	[CompilerGenerated]
	private void set_IsClickedEvent(bool value) { }

	[CompilerGenerated]
	private void set_IsHover(bool value) { }

	[CompilerGenerated]
	private void set_IsTouch(bool value) { }

}

