namespace DevToDev.Core.External.Tools.Queue;

internal interface ITaskQueue : IReleasable
{

	public Task<T> Enqueue(Func<Task`1<T>> task, TaskPriority priority) { }

}

