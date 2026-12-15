namespace ClientCore.DataUpdate;

public class DataUpdate : IDataUpdate
{
	private readonly IBinaryReadStream _stream; //Field offset: 0x10
	private readonly IReadBinarySerializer _serializer; //Field offset: 0x18

	public DataUpdate(IBinaryReadStream stream, IReadBinarySerializer serializer) { }

	public override void Apply(IData data) { }

}

