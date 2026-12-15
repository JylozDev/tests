namespace Game.Battle.Ui.Scroll;

public class ScrollWithSelector : MonoBehaviour
{
	private const float _tolerance = 0,001; //Field offset: 0x0
	[SerializeField]
	private float _scrollMoveSpeed; //Field offset: 0x20
	[SerializeField]
	private float _selectorMoveSpeed; //Field offset: 0x24
	[SerializeField]
	private RectTransform _selector; //Field offset: 0x28
	[SerializeField]
	private ScrollRectClamp _scroll; //Field offset: 0x30
	private int _index; //Field offset: 0x38
	private float _selectorFinalPosition; //Field offset: 0x3C
	private float _scrollFinalPosition; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsSelectorMoving>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private bool <IsScrollMovingToSelector>k__BackingField; //Field offset: 0x45

	private float ContentBottomDistance
	{
		private get { } //Length: 156
	}

	private float ContentTopDistance
	{
		private get { } //Length: 50
	}

	public bool IsDrag
	{
		 get { } //Length: 30
	}

	public private bool IsScrollMovingToSelector
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsSelectorMoving
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private float SelectorBottomDistance
	{
		private get { } //Length: 42
	}

	public float SelectorHeight
	{
		 get { } //Length: 118
	}

	private float SelectorTopDistance
	{
		private get { } //Length: 13
	}

	public ScrollWithSelector() { }

	private void CalculateScrollFinalPosition() { }

	private void CalculateSelectorFinalPosition() { }

	private void ForceMoveScroll() { }

	private void ForceMoveSelector() { }

	public void ForceMoveTo(int index) { }

	private float get_ContentBottomDistance() { }

	private float get_ContentTopDistance() { }

	public bool get_IsDrag() { }

	[CompilerGenerated]
	public bool get_IsScrollMovingToSelector() { }

	[CompilerGenerated]
	public bool get_IsSelectorMoving() { }

	private float get_SelectorBottomDistance() { }

	public float get_SelectorHeight() { }

	private float get_SelectorTopDistance() { }

	private bool GetNeedScrollMoving() { }

	private bool GetNeedSelectorMoving() { }

	public bool IsSelectorAboveScroll(float tolerance) { }

	public bool IsSelectorBelowScroll(float tolerance) { }

	private void LateUpdate() { }

	private void MoveScroll() { }

	private void MoveSelector() { }

	public void MoveSelectorOnly(int index) { }

	public void MoveTo(int index) { }

	[CompilerGenerated]
	private void set_IsScrollMovingToSelector(bool value) { }

	[CompilerGenerated]
	private void set_IsSelectorMoving(bool value) { }

}

