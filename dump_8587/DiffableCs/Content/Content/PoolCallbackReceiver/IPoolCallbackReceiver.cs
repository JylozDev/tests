namespace Content.PoolCallbackReceiver;

public interface IPoolCallbackReceiver
{

	public void OnPut(GameObject content) { }

	public void OnTake(GameObject content) { }

}

