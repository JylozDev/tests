namespace Framework.Core.Timer;

public interface ITimer : IAwaiter<Unit>, INotifyCompletion
{

	public void Stop() { }

}

