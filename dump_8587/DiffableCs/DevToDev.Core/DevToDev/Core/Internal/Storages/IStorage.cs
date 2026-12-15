namespace DevToDev.Core.Internal.Storages;

internal interface IStorage : IReleasable
{

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	public IRepository<TModel> CreateRepository(string tableName) { }

	public bool get_IsInitialized() { }

	public string GetSdkFolderPath() { }

	public Task Initialize(string appKey) { }

}

