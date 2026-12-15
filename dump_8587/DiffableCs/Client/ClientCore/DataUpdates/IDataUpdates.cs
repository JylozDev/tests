namespace ClientCore.DataUpdates;

public interface IDataUpdates
{

	public void Add(long tickIndex, IDataUpdate dataUpdate) { }

	public void Apply(IData data, long tickIndex) { }

	public void Clear() { }

}

