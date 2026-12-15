namespace Game.Global.UI.Camera;

[DefaultExecutionOrder(-100)]
public class CameraClickInputView : MonoBehaviour, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler, IBeginDragHandler, IEndDragHandler
{
	private const float _clickTime = 0,2; //Field offset: 0x0
	[CompilerGenerated]
	private Vector2 <ScreenPosition>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsClicked>k__BackingField; //Field offset: 0x28
	private int _pointerIdForClick; //Field offset: 0x2C
	private float _pointerDownTime; //Field offset: 0x30

	public private bool IsClicked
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

	public CameraClickInputView() { }

	[CompilerGenerated]
	public bool get_IsClicked() { }

	[CompilerGenerated]
	public Vector2 get_ScreenPosition() { }

	private void LateUpdate() { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	[CompilerGenerated]
	private void set_IsClicked(bool value) { }

	[CompilerGenerated]
	private void set_ScreenPosition(Vector2 value) { }

}

