namespace Game.Battle.NetStats.StatsGraph;

public class ConnectionStatsGraphView : StatsGraphView<ConnectionState>
{
	[SerializeField]
	private Color32 _disconnectedColor; //Field offset: 0x60
	[SerializeField]
	private Color32 _connectingColor; //Field offset: 0x64
	[SerializeField]
	private Color32 _authorizingColor; //Field offset: 0x68
	[SerializeField]
	private Color32 _connectedColor; //Field offset: 0x6C

	public ConnectionStatsGraphView() { }

	protected virtual void FillColumn(ConnectionState data, Color32[] textureData, int width, int height, int x) { }

	private Color32 GetColorByState(ConnectionState state) { }

}

