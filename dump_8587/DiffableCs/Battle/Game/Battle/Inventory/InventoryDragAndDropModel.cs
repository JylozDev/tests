namespace Game.Battle.Inventory;

public class InventoryDragAndDropModel
{
	[CompilerGenerated]
	private int <PointerId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsDragStarted>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <IsDragged>k__BackingField; //Field offset: 0x15
	[CompilerGenerated]
	private Vector3 <StartPosition>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Vector3 <MovePosition>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private IItemMoveContext <From>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Vector2 <ItemPosition>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Vector2 <ItemSize>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private IItemMoveContext <Hover>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private RectTransform <HoverRectTransform>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IsScrollStarted>k__BackingField; //Field offset: 0x58

	public private IItemMoveContext From
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IItemMoveContext Hover
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform HoverRectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsDragged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private bool IsDragStarted
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsScrollStarted
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Vector2 ItemPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector2 ItemSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public Vector3 MovePosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public private int PointerId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Vector3 StartPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public InventoryDragAndDropModel() { }

	public void Clear() { }

	public void ClearHover() { }

	[CompilerGenerated]
	public IItemMoveContext get_From() { }

	[CompilerGenerated]
	public IItemMoveContext get_Hover() { }

	[CompilerGenerated]
	public RectTransform get_HoverRectTransform() { }

	[CompilerGenerated]
	public bool get_IsDragged() { }

	[CompilerGenerated]
	public bool get_IsDragStarted() { }

	[CompilerGenerated]
	public bool get_IsScrollStarted() { }

	[CompilerGenerated]
	public Vector2 get_ItemPosition() { }

	[CompilerGenerated]
	public Vector2 get_ItemSize() { }

	[CompilerGenerated]
	public Vector3 get_MovePosition() { }

	[CompilerGenerated]
	public int get_PointerId() { }

	[CompilerGenerated]
	public Vector3 get_StartPosition() { }

	[CompilerGenerated]
	private void set_From(IItemMoveContext value) { }

	[CompilerGenerated]
	private void set_Hover(IItemMoveContext value) { }

	[CompilerGenerated]
	private void set_HoverRectTransform(RectTransform value) { }

	[CompilerGenerated]
	public void set_IsDragged(bool value) { }

	[CompilerGenerated]
	private void set_IsDragStarted(bool value) { }

	[CompilerGenerated]
	private void set_IsScrollStarted(bool value) { }

	[CompilerGenerated]
	private void set_ItemPosition(Vector2 value) { }

	[CompilerGenerated]
	private void set_ItemSize(Vector2 value) { }

	[CompilerGenerated]
	public void set_MovePosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_PointerId(int value) { }

	[CompilerGenerated]
	private void set_StartPosition(Vector3 value) { }

	public void SetHover(IItemMoveContext hover, RectTransform rectTransform) { }

	public void StartDrag(Vector3 viewPosition, int pointerId, Vector2 itemPosition, Vector2 itemSize, IItemMoveContext from) { }

	public void StartScroll(int pointerId) { }

	public void StopDrag() { }

	public void StopScroll() { }

}

