namespace Utils.UiState;

public class StateGridLayoutGroupInfo : StateInfo<GridLayoutGroup>
{
	[SerializeField]
	private RectOffset _padding; //Field offset: 0x18
	[SerializeField]
	private Vector2 _cellSize; //Field offset: 0x20
	[SerializeField]
	private Vector2 _spacing; //Field offset: 0x28
	[SerializeField]
	private Corner _startCorner; //Field offset: 0x30
	[SerializeField]
	private Axis _startAxis; //Field offset: 0x34
	[SerializeField]
	private TextAnchor _childAlignment; //Field offset: 0x38
	[SerializeField]
	private Constraint _constraint; //Field offset: 0x3C
	[SerializeField]
	private int _constraintCount; //Field offset: 0x40

	public StateGridLayoutGroupInfo() { }

	public virtual void Apply(GridLayoutGroup target) { }

	public virtual void Take(GridLayoutGroup target) { }

}

