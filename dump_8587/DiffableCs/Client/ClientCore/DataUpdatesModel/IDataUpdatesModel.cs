namespace ClientCore.DataUpdatesModel;

public interface IDataUpdatesModel : IEnumerable<IDataUpdates>, IEnumerable
{

	public IDataUpdates Get(int id) { }

	public void Remove(int id) { }

	public bool TryGet(int id, out IDataUpdates dataUpdates) { }

}

