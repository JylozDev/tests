namespace DevToDev.Core.External.Tools.Dispatcher;

internal interface IMainThreadDispatcher
{

	public Task<T> InvokeInMainThread(Func<T> method) { }

}

