namespace ClientCore.DataUpdates;

public class DataUpdates : IDataUpdates
{
	private readonly Queue<ValueTuple`2<Int64, IDataUpdate>> _dataUpdates; //Field offset: 0x10

	public DataUpdates() { }

	public override void Add(long tickIndex, IDataUpdate dataUpdate) { }

	public override void Apply(IData data, long tickIndex) { }

	public override void Clear() { }

}

