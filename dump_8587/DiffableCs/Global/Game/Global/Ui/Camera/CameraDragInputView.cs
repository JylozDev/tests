namespace Game.Global.UI.Camera;

[DefaultExecutionOrder(-100)]
public class CameraDragInputView : MonoBehaviour, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
	[CompilerGenerated]
	private Vector2 <ScreenPosition>k__BackingField; //Field offset: 0x20
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerId", "position"})]
	private ValueTuple<Int32, Vector2> _firstTap; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerId", "position"})]
	private ValueTuple<Int32, Vector2> _secondTap; //Field offset: 0x34
	[CompilerGenerated]
	private bool <IsDragged>k__BackingField; //Field offset: 0x40

	public Vector2 FirstTapPosition
	{
		 get { } //Length: 19
	}

	public bool HasSecondTap
	{
		 get { } //Length: 80
	}

	public private bool IsDragged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Vector2 ScreenPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public Vector2 SecondTapPosition
	{
		 get { } //Length: 19
	}

	public CameraDragInputView() { }

	public Vector2 get_FirstTapPosition() { }

	public bool get_HasSecondTap() { }

	[CompilerGenerated]
	public bool get_IsDragged() { }

	[CompilerGenerated]
	public Vector2 get_ScreenPosition() { }

	public Vector2 get_SecondTapPosition() { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	[CompilerGenerated]
	private void set_IsDragged(bool value) { }

	[CompilerGenerated]
	private void set_ScreenPosition(Vector2 value) { }

	private void UpdateScreenPosition() { }

	private void UpdateTaps(PointerEventData eventData) { }

}

