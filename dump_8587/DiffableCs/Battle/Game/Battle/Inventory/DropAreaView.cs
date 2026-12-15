namespace Game.Battle.Inventory;

public class DropAreaView : MonoBehaviour, IDropHandler, IEventSystemHandler
{
	[CompilerGenerated]
	private bool <IsDropped>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Vector3 <StartPosition>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private Vector2 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <PointerId>k__BackingField; //Field offset: 0x38

	public private bool IsDropped
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int PointerId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Vector2 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector3 StartPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public DropAreaView() { }

	[CompilerGenerated]
	public bool get_IsDropped() { }

	[CompilerGenerated]
	public int get_PointerId() { }

	[CompilerGenerated]
	public Vector2 get_Position() { }

	[CompilerGenerated]
	public Vector3 get_StartPosition() { }

	public override void OnDrop(PointerEventData eventData) { }

	public void ResetDrop() { }

	[CompilerGenerated]
	private void set_IsDropped(bool value) { }

	[CompilerGenerated]
	private void set_PointerId(int value) { }

	[CompilerGenerated]
	private void set_Position(Vector2 value) { }

	[CompilerGenerated]
	private void set_StartPosition(Vector3 value) { }

}

