namespace ClientCore.DataUpdatesModel;

public class DataUpdatesModel : IDataUpdatesModel, IEnumerable<IDataUpdates>, IEnumerable
{
	private readonly Dictionary<Int32, IDataUpdates> _items; //Field offset: 0x10

	public DataUpdatesModel() { }

	public override IDataUpdates Get(int id) { }

	public override IEnumerator<IDataUpdates> GetEnumerator() { }

	public override void Remove(int id) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGet(int id, out IDataUpdates dataUpdates) { }

}

