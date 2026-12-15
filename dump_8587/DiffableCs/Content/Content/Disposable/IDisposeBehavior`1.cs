namespace Content.Disposable;

public interface IDisposeBehavior
{

	public void Dispose(IDisposableContent<T> content) { }

}

