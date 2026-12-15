namespace Models.Utils.Pool;

public interface IPool
{

	public T Get() { }

	public void Release(T item) { }

}

