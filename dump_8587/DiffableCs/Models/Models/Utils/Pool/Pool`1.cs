namespace Models.Utils.Pool;

public class Pool : IPool<T>
{
	private readonly Func<T> _build; //Field offset: 0x0
	private readonly Queue<T> _items; //Field offset: 0x0

	public Pool`1(Func<T> build, int startCount) { }

	public override T Get() { }

	public override void Release(T item) { }

}

