namespace UI.InfiniteScroll;

public class VerticalSegmentScroll : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler
{
	internal sealed class Build : MulticastDelegate
	{

		public Build(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TData data, out RectTransform rect, AsyncCallback callback, object object) { }

		public override void EndInvoke(out RectTransform rect, IAsyncResult result) { }

		public override void Invoke(TData data, out RectTransform rect) { }

	}

	private struct Data
	{
		public FillState<TData> State; //Field offset: 0x0
		public TData Model; //Field offset: 0x0
		public RectTransform Rt; //Field offset: 0x0
		public float PlaceholderHeight; //Field offset: 0x0
		public float Spacing; //Field offset: 0x0

		public float GetHeight() { }

	}

	internal sealed class Destroy : MulticastDelegate
	{

		public Destroy(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TData data, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(TData data) { }

	}

	internal enum FillState : int
	{
		Placeholder = 0,
		RealView = 1,
	}

	internal enum MovementType : int
	{
		Unrestricted = 0,
		Elastic = 1,
		Clamped = 2,
	}

	internal enum ScrollbarVisibility : int
	{
		Permanent = 0,
		AutoHide = 1,
	}

	[SerializeField]
	private RectTransform _viewport; //Field offset: 0x0
	private SlidingSegmentTree _tree; //Field offset: 0x0
	private SlidingList<Data<TData>> _data; //Field offset: 0x0
	private float _normalizedPositionOnRebuild; //Field offset: 0x0
	private bool _setNormalizedPositionOnRebuild; //Field offset: 0x0
	private Vector2 _contentDragStartAnchoredPosition; //Field offset: 0x0
	private Vector2 _cursorDragStartPosition; //Field offset: 0x0
	private int _startBoundIndex; //Field offset: 0x0
	private int _endBoundIndex; //Field offset: 0x0
	private Vector2 _wasPosition; //Field offset: 0x0
	private Bounds _viewportBounds; //Field offset: 0x0
	private float _velocity; //Field offset: 0x0
	private bool _isScrollbarDirty; //Field offset: 0x0
	private bool _relocate; //Field offset: 0x0
	private bool _isScrolled; //Field offset: 0x0
	private bool _isDragged; //Field offset: 0x0
	private SlidingSegmentTree _slidingSegmentTree; //Field offset: 0x0
	[Range(0, 1)]
	[SerializeField]
	private float _minScrollSize; //Field offset: 0x0
	[SerializeField]
	private Scrollbar _scrollbar; //Field offset: 0x0
	[SerializeField]
	private ScrollbarVisibility<TData> _scrollbarVisibility; //Field offset: 0x0
	[SerializeField]
	private float _scrollSensitivity; //Field offset: 0x0
	[SerializeField]
	private float _decelerationRate; //Field offset: 0x0
	[SerializeField]
	private MovementType<TData> _movementType; //Field offset: 0x0
	[SerializeField]
	private float _elasticity; //Field offset: 0x0
	[SerializeField]
	[Space]
	private bool _inertia; //Field offset: 0x0
	[SerializeField]
	private float _spacing; //Field offset: 0x0
	[SerializeField]
	private float _placeholderLength; //Field offset: 0x0
	[SerializeField]
	private RectTransform _content; //Field offset: 0x0
	private Build<TData> _build; //Field offset: 0x0
	private Destroy<TData> _destroy; //Field offset: 0x0

	public bool IsAtEnd
	{
		 get { } //Length: 66
	}

	public bool IsInited
	{
		 get { } //Length: 12
	}

	public float NormalizedPosition
	{
		 get { } //Length: 175
		 set { } //Length: 169
	}

	public VerticalSegmentScroll`1() { }

	private void Add(TData data, float spacing) { }

	private float CalculateOffset(float delta) { }

	public void ClearData() { }

	public void Enqueue(TData data) { }

	private void EnsureItemsVisibilityNearPivot() { }

	public bool get_IsAtEnd() { }

	public bool get_IsInited() { }

	public float get_NormalizedPosition() { }

	private float GetHeightByIndex(int index) { }

	private float GetPivotingPosition() { }

	public void InitData(IEnumerable<TData> collection, int capacity, Build<TData> build, Destroy<TData> destroy) { }

	private void Instantiate(int index) { }

	private float InternalCalculateOffset(MovementType<TData> movementType, float delta) { }

	private void LateUpdate() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void Release(int index) { }

	private void Relocate() { }

	public void ResolveScrolling() { }

	private static float RubberDelta(float overStretching, float viewSize) { }

	public void set_NormalizedPosition(float value) { }

	private void SetNormalizedPosition(float np) { }

	public void SetNormalizedPositionOnRebuild(float np) { }

	private override void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IInitializePotentialDragHandler.OnInitializePotentialDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IScrollHandler.OnScroll(PointerEventData eventData) { }

	private void UpdateBounds() { }

	private void UpdateScrollbars() { }

}

