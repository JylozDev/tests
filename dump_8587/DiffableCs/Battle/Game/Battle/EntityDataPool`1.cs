namespace Game.Battle;

public class EntityDataPool
{
	private readonly ObjectPool<T> _pool; //Field offset: 0x0
	private readonly Dictionary<Int32, T> _entities; //Field offset: 0x0

	public EntityDataPool`1(Func<T> build) { }

	public T Get(int entityId) { }

	public void Release(int entityId) { }

}

