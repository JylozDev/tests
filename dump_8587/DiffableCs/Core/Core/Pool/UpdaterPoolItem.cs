namespace Core.Pool;

public abstract class UpdaterPoolItem
{
	private ObjectPool<Object> _updaterPool; //Field offset: 0x10
	private Action _poolDispose; //Field offset: 0x18

	protected UpdaterPoolItem() { }

	protected abstract void Dispose() { }

	internal Action GetDisposeAction(ObjectPool<Object> updaterPool) { }

	protected override void OnUpdate() { }

	private void PoolDispose() { }

	public void Update() { }

}

