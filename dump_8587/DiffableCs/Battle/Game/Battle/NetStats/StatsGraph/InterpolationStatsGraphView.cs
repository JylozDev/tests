namespace Game.Battle.NetStats.StatsGraph;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"value", "state"})]
public class InterpolationStatsGraphView : StatsGraphView<ValueTuple`2<Int32, InterpolationState>>
{
	[SerializeField]
	public TextMeshProUGUI MaxValue; //Field offset: 0x60
	[SerializeField]
	private Color32 _interpolationColor; //Field offset: 0x68
	[SerializeField]
	private Color32 _interpolationBackgroundColor; //Field offset: 0x6C
	[SerializeField]
	private Color32 _extrapolationColor; //Field offset: 0x70
	[SerializeField]
	private Color32 _extrapolationBackgroundColor; //Field offset: 0x74

	public InterpolationStatsGraphView() { }

	protected virtual void FillColumn(ValueTuple<Int32, InterpolationState> data, Color32[] textureData, int width, int height, int x) { }

	private ValueTuple<Color32, Color32> GetColorsByState(InterpolationState state) { }

}

