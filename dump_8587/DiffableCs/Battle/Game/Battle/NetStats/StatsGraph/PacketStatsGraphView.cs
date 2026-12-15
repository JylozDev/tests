namespace Game.Battle.NetStats.StatsGraph;

public class PacketStatsGraphView : StatsGraphView<FramePacketsModel>, ISerializationCallbackReceiver
{
	[SerializeField]
	public TextMeshProUGUI MaxValue; //Field offset: 0x60
	[SerializeField]
	private PaletteColor _separatorColor; //Field offset: 0x68
	[SerializeField]
	private PaletteColor _updateDiffColor; //Field offset: 0x70
	[SerializeField]
	private PaletteColor _updateWholeColor; //Field offset: 0x78
	[SerializeField]
	private PaletteColor _initColor; //Field offset: 0x80
	[SerializeField]
	private PaletteColor _notificationColor; //Field offset: 0x88
	[SerializeField]
	private PaletteColor _debugColor; //Field offset: 0x90
	[SerializeField]
	private PaletteColor _otherwiseColor; //Field offset: 0x98
	[SerializeField]
	public int AmountBytesPerPixel; //Field offset: 0xA0
	[SerializeField]
	private int _separatorBlockSize; //Field offset: 0xA4
	[SerializeField]
	private int _minimumBlockSize; //Field offset: 0xA8
	[SerializeField]
	private PaletteColor _mtuLineColor; //Field offset: 0xB0
	private Color[] _horizontalMTULine; //Field offset: 0xB8
	private Color _mtuLine; //Field offset: 0xC0
	private Color32 _separator; //Field offset: 0xD0
	private Color32 _updateDiff; //Field offset: 0xD4
	private Color32 _updateWhole; //Field offset: 0xD8
	private Color32 _init; //Field offset: 0xDC
	private Color32 _notification; //Field offset: 0xE0
	private Color32 _debug; //Field offset: 0xE4
	private Color32 _anticheat; //Field offset: 0xE8
	private Color32 _otherwise; //Field offset: 0xEC

	public PacketStatsGraphView() { }

	private void FillBlock(ref int y, int size, Color32 color, Color32[] textureData, int height, int width, int x) { }

	protected virtual void FillColumn(FramePacketsModel data, Color32[] textureData, int width, int height, int x) { }

	public virtual void OnAfterDeserialize() { }

	private Color32 PacketNameToColor(NetworkStatsPacketType networkStatsPacketType) { }

	protected virtual void PostProcessing(Texture2D texture2D, int width) { }

}

