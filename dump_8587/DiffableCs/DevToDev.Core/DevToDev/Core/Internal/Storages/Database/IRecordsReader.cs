namespace DevToDev.Core.Internal.Storages.Database;

internal interface IRecordsReader : IDisposable
{

	public Dictionary<String, Object> GetData() { }

	public bool ReadNext() { }

}

