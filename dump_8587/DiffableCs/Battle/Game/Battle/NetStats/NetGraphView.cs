namespace Game.Battle.NetStats;

public class NetGraphView : MonoBehaviour
{
	[SerializeField]
	private GameObject _gameObject; //Field offset: 0x20
	[SerializeField]
	private InterpolationStatsGraphView _interpolationStatsGraphView; //Field offset: 0x28
	[SerializeField]
	private InputsStatsGraphView _inputsStatsGraphView; //Field offset: 0x30
	[SerializeField]
	private PacketStatsGraphView _packetStatsGraphView; //Field offset: 0x38
	[SerializeField]
	private ConnectionStatsGraphView _connectionStatsGraphView; //Field offset: 0x40
	[SerializeField]
	private GameObject _packetStats; //Field offset: 0x48
	private Nullable<Boolean> _isEnabled; //Field offset: 0x50

	public ConnectionStatsGraphView ConnectionStatsGraphView
	{
		 get { } //Length: 5
	}

	public InputsStatsGraphView InputsStatsGraphView
	{
		 get { } //Length: 5
	}

	public InterpolationStatsGraphView InterpolationStatsGraphView
	{
		 get { } //Length: 5
	}

	public PacketStatsGraphView PacketStatsGraphView
	{
		 get { } //Length: 5
	}

	public NetGraphView() { }

	public ConnectionStatsGraphView get_ConnectionStatsGraphView() { }

	public InputsStatsGraphView get_InputsStatsGraphView() { }

	public InterpolationStatsGraphView get_InterpolationStatsGraphView() { }

	public PacketStatsGraphView get_PacketStatsGraphView() { }

	public void SetEnabled(bool value) { }

	[Conditional("DEVELOP")]
	public void ShowPacketStats() { }

	private void Start() { }

}

