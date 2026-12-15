namespace Game.Battle.Entities.Player.Debug;

public class DebugNetStatsView : MonoBehaviour
{
	[SerializeField]
	private GameObject _gameObject; //Field offset: 0x20
	[DebugGUIPrint]
	public bool ConnectionActive; //Field offset: 0x28
	[DebugGUIPrint]
	public float Mtu; //Field offset: 0x2C
	[DebugGUIPrint]
	public float PacketLoss; //Field offset: 0x30
	[DebugGUIPrint]
	public float RawRtt; //Field offset: 0x34
	[DebugGUIPrint]
	public float Rtt; //Field offset: 0x38
	[DebugGUIPrint]
	public float Shift; //Field offset: 0x3C
	[DebugGUIPrint]
	public float InterpolationTime; //Field offset: 0x40
	[DebugGUIPrint]
	public float PlayerAheadOfServerTime; //Field offset: 0x44
	[DebugGUIPrint]
	public float UpdateTimeBufferAverage; //Field offset: 0x48
	[DebugGUIPrint]
	public float InputTimeBufferAverage; //Field offset: 0x4C
	[DebugGUIPrint]
	public float UpdateTimeBufferSize; //Field offset: 0x50
	[DebugGUIPrint]
	public float InputTimeBufferSize; //Field offset: 0x54
	[DebugGUIPrint]
	public float PacketsSent; //Field offset: 0x58
	[DebugGUIPrint]
	public float PacketsLost; //Field offset: 0x5C
	[DebugGUIPrint]
	public float IncomingDataTotal; //Field offset: 0x60
	[DebugGUIPrint]
	public float OutgoingDataTotal; //Field offset: 0x64
	[DebugGUIPrint]
	public float ExtrapolationsCount; //Field offset: 0x68
	[DebugGUIPrint]
	public string TickIndexRollback; //Field offset: 0x70
	[DebugGUIPrint]
	public int LastInitPacketSize; //Field offset: 0x78
	[DebugGUIPrint]
	public float AverageDiffPacketSize; //Field offset: 0x7C
	[DebugGUIPrint]
	public int NotificationPacketRate; //Field offset: 0x80
	[DebugGUIPrint]
	public float AverageNotificationPacketSize; //Field offset: 0x84
	[DebugGUIPrint]
	public int WholePacketsRate; //Field offset: 0x88
	private bool _isEnabled; //Field offset: 0x8C

	public DebugNetStatsView() { }

	public void SetEnabled(bool value) { }

	private void Start() { }

}

