namespace Game.Global.UI.Camera;

[DefaultExecutionOrder(-100)]
public class CameraHoverInputView : MonoBehaviour, IPointerMoveHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[CompilerGenerated]
	private Vector2 <ScreenPosition>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsHover>k__BackingField; //Field offset: 0x28

	public private bool IsHover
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

	public CameraHoverInputView() { }

	[CompilerGenerated]
	public bool get_IsHover() { }

	[CompilerGenerated]
	public Vector2 get_ScreenPosition() { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerMove(PointerEventData eventData) { }

	[CompilerGenerated]
	private void set_IsHover(bool value) { }

	[CompilerGenerated]
	private void set_ScreenPosition(Vector2 value) { }

}

