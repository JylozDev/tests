namespace Content.PoolCallbackReceiver;

public class PoolEmptyCallbackReceiver : IPoolCallbackReceiver
{
	public static readonly PoolEmptyCallbackReceiver Instance; //Field offset: 0x0

	private static PoolEmptyCallbackReceiver() { }

	private PoolEmptyCallbackReceiver() { }

	public override void OnPut(GameObject content) { }

	public override void OnTake(GameObject content) { }

}

