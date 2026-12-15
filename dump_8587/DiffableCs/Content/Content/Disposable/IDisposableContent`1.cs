namespace Content.Disposable;

public interface IDisposableContent : IDisposable
{

	public T Value
	{
		 get { } //Length: 0
	}

	public T get_Value() { }

}

