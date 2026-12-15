namespace UI.Paginator;

public class PaginatorView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <AnimateContentPosition>d__31 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PaginatorView <>4__this; //Field offset: 0x20
		public Vector2 targetPosition; //Field offset: 0x28
		private Vector2 <startPosition>5__2; //Field offset: 0x30
		private float <elapsedTime>5__3; //Field offset: 0x38

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <AnimateContentPosition>d__31(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private const float _animationDuration = 0,5; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <PreviousButton>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <NextButton>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <Content>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private RectTransform viewport; //Field offset: 0x38
	[SerializeField]
	private GridLayoutGroup gridLayout; //Field offset: 0x40
	[SerializeField]
	public List<PageIndicatorView> Indicators; //Field offset: 0x48
	[CompilerGenerated]
	private List<PageIndicatorView> <ActiveIndicators>k__BackingField; //Field offset: 0x50
	private float _leftOffset; //Field offset: 0x58
	private float _rightOffset; //Field offset: 0x5C
	private float _indicatorWidth; //Field offset: 0x60
	private float _indicatorsSpacing; //Field offset: 0x64
	private float _contentWidth; //Field offset: 0x68
	private int _selectedPage; //Field offset: 0x6C
	private Coroutine _moveCoroutine; //Field offset: 0x70

	public private List<PageIndicatorView> ActiveIndicators
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView NextButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView PreviousButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PaginatorView() { }

	[IteratorStateMachine(typeof(<AnimateContentPosition>d__31))]
	private IEnumerator AnimateContentPosition(Vector2 targetPosition) { }

	private void Awake() { }

	[CompilerGenerated]
	public List<PageIndicatorView> get_ActiveIndicators() { }

	[CompilerGenerated]
	public RectTransform get_Content() { }

	[CompilerGenerated]
	public ClickButtonView get_NextButton() { }

	[CompilerGenerated]
	public ClickButtonView get_PreviousButton() { }

	public void SelectPage(int pageIndex) { }

	[CompilerGenerated]
	private void set_ActiveIndicators(List<PageIndicatorView> value) { }

	[CompilerGenerated]
	private void set_Content(RectTransform value) { }

	[CompilerGenerated]
	private void set_NextButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_PreviousButton(ClickButtonView value) { }

	public void SetTotalPages(int totalPages) { }

	private void StartMoveCoroutine(Vector2 targetPosition) { }

	private void UpdateIndicatorsStates() { }

}

