namespace DevToDev.Core.Internal.Storages;

internal interface IRepository
{

	public void Add(TModel entry) { }

	public void Clear() { }

	public bool Contains(TModel entry) { }

	public TModel Get(long id) { }

	public TModel[] GetAll() { }

	public bool Remove(TModel entry) { }

	public void Update(TModel entry) { }

}

