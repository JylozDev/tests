namespace UI;

public class PointerMoveView : MonoBehaviour, IPointerMoveHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[CompilerGenerated]
	private bool <IsHover>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsPointerMove>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private bool <IsPointerEnter>k__BackingField; //Field offset: 0x22
	[CompilerGenerated]
	private bool <IsPointerExit>k__BackingField; //Field offset: 0x23

	public private bool IsHover
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsPointerEnter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsPointerExit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsPointerMove
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public PointerMoveView() { }

	[CompilerGenerated]
	public bool get_IsHover() { }

	[CompilerGenerated]
	public bool get_IsPointerEnter() { }

	[CompilerGenerated]
	public bool get_IsPointerExit() { }

	[CompilerGenerated]
	public bool get_IsPointerMove() { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerMove(PointerEventData eventData) { }

	public void ResetView() { }

	[CompilerGenerated]
	private void set_IsHover(bool value) { }

	[CompilerGenerated]
	private void set_IsPointerEnter(bool value) { }

	[CompilerGenerated]
	private void set_IsPointerExit(bool value) { }

	[CompilerGenerated]
	private void set_IsPointerMove(bool value) { }

}

