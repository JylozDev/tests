namespace Framework.Async.StateMachineRunner;

[NullableContext(1)]
public interface IStateMachineRunner : IDisposable
{

	public Action MoveNext
	{
		 get { } //Length: 0
	}

	public Action get_MoveNext() { }

}

