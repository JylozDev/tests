namespace Game.Battle.Map;

public class MultiTouchScrollRect : ScrollRectClamp
{
	private const int _minimumTouchCount = 1; //Field offset: 0x0
	private const int _maximumTouchCount = 2; //Field offset: 0x0
	private int _initialTouchCount; //Field offset: 0x150

	private Vector2 MultiTouchPosition
	{
		private get { } //Length: 472
	}

	public MultiTouchScrollRect() { }

	private Vector2 get_MultiTouchPosition() { }

	public virtual void OnBeginDrag(PointerEventData eventData) { }

	protected virtual void OnDisable() { }

	public virtual void OnDrag(PointerEventData eventData) { }

	protected virtual void OnEnable() { }

	public virtual void OnEndDrag(PointerEventData eventData) { }

	private void Update() { }

}

