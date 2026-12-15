namespace Framework.Core.SynchronizationContext;

[NullableContext(1)]
public interface IActionQueue
{

	public void Enqueue(Action action) { }

}

