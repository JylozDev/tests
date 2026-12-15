namespace Utils.UiState;

public class StatePitchGridLayoutGroupInfo : StateInfo<PitchGridLayoutGroup>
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
	private float _skewX; //Field offset: 0x40
	[SerializeField]
	private float _skewY; //Field offset: 0x44

	public StatePitchGridLayoutGroupInfo() { }

	public virtual void Apply(PitchGridLayoutGroup target) { }

	public virtual void Take(PitchGridLayoutGroup target) { }

}

