namespace UI;

public class DraggableItemView : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[CompilerGenerated]
	private bool <IsBeginDrag>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsDrag>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private bool <IsEndDrag>k__BackingField; //Field offset: 0x22
	[CompilerGenerated]
	private PointerEventData <LastPointerEventData>k__BackingField; //Field offset: 0x28
	private int _pointerId; //Field offset: 0x30

	public private bool IsBeginDrag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsDrag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private bool IsDragStarted
	{
		private get { } //Length: 8
	}

	public private bool IsEndDrag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PointerEventData LastPointerEventData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public DraggableItemView() { }

	public void Clear() { }

	[CompilerGenerated]
	public bool get_IsBeginDrag() { }

	[CompilerGenerated]
	public bool get_IsDrag() { }

	private bool get_IsDragStarted() { }

	[CompilerGenerated]
	public bool get_IsEndDrag() { }

	[CompilerGenerated]
	public PointerEventData get_LastPointerEventData() { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	private void OnDisable() { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	private void SaveData(PointerEventData eventData) { }

	[CompilerGenerated]
	private void set_IsBeginDrag(bool value) { }

	[CompilerGenerated]
	private void set_IsDrag(bool value) { }

	[CompilerGenerated]
	private void set_IsEndDrag(bool value) { }

	[CompilerGenerated]
	private void set_LastPointerEventData(PointerEventData value) { }

}

