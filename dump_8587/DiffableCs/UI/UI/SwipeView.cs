namespace UI;

public class SwipeView : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[SerializeField]
	private float _threshold; //Field offset: 0x20
	[SerializeField]
	private RectTransform _area; //Field offset: 0x28
	private Vector2 _startPosition; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsDragging>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private float <Offset>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private int <Direction>k__BackingField; //Field offset: 0x40

	public private int Direction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsDragging
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float Offset
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public SwipeView() { }

	[CompilerGenerated]
	public int get_Direction() { }

	[CompilerGenerated]
	public bool get_IsDragging() { }

	[CompilerGenerated]
	public float get_Offset() { }

	private Vector2 GetLocalPosition(PointerEventData eventData) { }

	private void LateUpdate() { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	private void OnDisable() { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	[CompilerGenerated]
	private void set_Direction(int value) { }

	[CompilerGenerated]
	private void set_IsDragging(bool value) { }

	[CompilerGenerated]
	private void set_Offset(float value) { }

}

