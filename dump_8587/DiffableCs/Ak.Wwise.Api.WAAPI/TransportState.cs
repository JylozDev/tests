//Type is in global namespace

public class TransportState : JsonSerializable
{
	public string gameObject; //Field offset: 0x10
	public string state; //Field offset: 0x18
	public string object; //Field offset: 0x20
	public int transport; //Field offset: 0x28

	public TransportState() { }

}

