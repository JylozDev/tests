namespace Framework.Network.Client.TransportPeer;

public class StatisticParameter
{
	private uint _oldValue; //Field offset: 0x10
	private uint _current; //Field offset: 0x14

	public uint Value
	{
		 get { } //Length: 7
	}

	public StatisticParameter() { }

	public uint get_Value() { }

	public void Update(uint newValue) { }

}

