namespace Game.Battle.Entities.Player.Debug.ReplicationBytes;

public class DebugReplicationPacketsBytesView : MonoBehaviour
{
	[SerializeField]
	private bool _isEnabled; //Field offset: 0x20
	[SerializeField]
	private int _packetsCount; //Field offset: 0x24
	[SerializeField]
	private bool _resultsToLog; //Field offset: 0x28
	[SerializeField]
	private bool _clear; //Field offset: 0x29

	public bool ClearFlag
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool IsEnabled
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public int PacketsCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool ResultsToLogFlag
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public DebugReplicationPacketsBytesView() { }

	public bool get_ClearFlag() { }

	public bool get_IsEnabled() { }

	public int get_PacketsCount() { }

	public bool get_ResultsToLogFlag() { }

	public void set_ClearFlag(bool value) { }

	public void set_IsEnabled(bool value) { }

	public void set_PacketsCount(int value) { }

	public void set_ResultsToLogFlag(bool value) { }

}

