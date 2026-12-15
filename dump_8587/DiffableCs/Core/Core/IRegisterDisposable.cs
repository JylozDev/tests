namespace Core;

public interface IRegisterDisposable : IDisposable
{

	public bool IsDisposed
	{
		 get { } //Length: 0
	}

	public bool get_IsDisposed() { }

	public void Register(Action action) { }

}

