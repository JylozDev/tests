namespace Game.Battle.NetStats.StatsGraph;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"value", "state"})]
public class InputsStatsGraphView : StatsGraphView<ValueTuple`2<Int32, InputState>>
{
	[SerializeField]
	public TextMeshProUGUI MaxValue; //Field offset: 0x60
	[SerializeField]
	private Color32 _noInputColor; //Field offset: 0x68
	[SerializeField]
	private Color32 _noInputBackgroundColor; //Field offset: 0x6C
	[SerializeField]
	private Color32 _sentColor; //Field offset: 0x70
	[SerializeField]
	private Color32 _sentBackgroundColor; //Field offset: 0x74
	[SerializeField]
	private Color32 _deliveredColor; //Field offset: 0x78
	[SerializeField]
	private Color32 _deliveredBackgroundColor; //Field offset: 0x7C
	[SerializeField]
	private Color32 _lateColor; //Field offset: 0x80
	[SerializeField]
	private Color32 _lateBackgroundColor; //Field offset: 0x84

	public InputsStatsGraphView() { }

	protected virtual void FillColumn(ValueTuple<Int32, InputState> data, Color32[] textureData, int width, int height, int x) { }

	private ValueTuple<Color32, Color32> GetColorsByState(InputState state) { }

}

