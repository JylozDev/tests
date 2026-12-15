namespace Content.PoolCallbackReceiver;

public class PoolHideCallbackReceiver : IPoolCallbackReceiver
{
	public static readonly PoolHideCallbackReceiver Instance; //Field offset: 0x0

	private static PoolHideCallbackReceiver() { }

	private PoolHideCallbackReceiver() { }

	public override void OnPut(GameObject content) { }

	public override void OnTake(GameObject content) { }

}

