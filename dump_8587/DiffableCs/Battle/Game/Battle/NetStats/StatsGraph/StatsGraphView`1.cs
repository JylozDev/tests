namespace Game.Battle.NetStats.StatsGraph;

public abstract class StatsGraphView : MonoBehaviour, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public StatsGraphView<TData> <>4__this; //Field offset: 0x0
		public Sprite sprite; //Field offset: 0x0

		public <>c__DisplayClass9_0() { }

		internal void <Init>b__0() { }

	}

	[SerializeField]
	private Image _image; //Field offset: 0x0
	[SerializeField]
	protected PaletteColor _background; //Field offset: 0x0
	protected Color32 _backgroundColor; //Field offset: 0x0
	private Texture2D _texture; //Field offset: 0x0
	private Color32[] _emptyColumn; //Field offset: 0x0
	private int _width; //Field offset: 0x0
	private int _height; //Field offset: 0x0
	private int _size; //Field offset: 0x0
	private Color32[] _textureData; //Field offset: 0x0

	protected StatsGraphView`1() { }

	public void DrawGraph(IReadOnlyCollection<TData> datas) { }

	protected abstract void FillColumn(TData data, Color32[] textureData, int width, int height, int x) { }

	public void Init(int width, int height, IRegisterDisposable registerDisposable) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	protected override void PostProcessing(Texture2D texture2D, int width) { }

}

