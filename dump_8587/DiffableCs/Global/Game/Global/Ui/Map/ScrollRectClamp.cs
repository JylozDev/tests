namespace Game.Global.UI.Map;

public class ScrollRectClamp : ScrollRect, IPointerMoveHandler, IEventSystemHandler
{
	[SerializeField]
	private RectTransform _rectTransform; //Field offset: 0x130
	private bool _isDragAvailable; //Field offset: 0x138
	private bool _isLocked; //Field offset: 0x139
	private PointerEventData _pointerEventData; //Field offset: 0x140
	[CompilerGenerated]
	private bool <IsDrag>k__BackingField; //Field offset: 0x148

	public private bool IsDrag
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public ScrollRectClamp() { }

	[CompilerGenerated]
	public bool get_IsDrag() { }

	public virtual void OnBeginDrag(PointerEventData eventData) { }

	public virtual void OnDrag(PointerEventData eventData) { }

	public virtual void OnEndDrag(PointerEventData eventData) { }

	public override void OnPointerMove(PointerEventData eventData) { }

	public virtual void OnScroll(PointerEventData data) { }

	[CompilerGenerated]
	private void set_IsDrag(bool value) { }

	public void SetDragAvailable(bool newState) { }

	public void SetLocked(bool isLocked) { }

}

