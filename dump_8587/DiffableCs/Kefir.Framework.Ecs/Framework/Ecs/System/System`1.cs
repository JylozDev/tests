namespace Framework.Ecs.System;

[Nullable(0)]
[NullableContext(1)]
public abstract class System : ISystem<T>, IUpdateSystem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public System<T> <>4__this; //Field offset: 0x0
		public int id; //Field offset: 0x0
		[Nullable(0)]
		public T component; //Field offset: 0x0

		public <>c__DisplayClass8_0() { }

		internal void <Add>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public System<T> <>4__this; //Field offset: 0x0
		public int id; //Field offset: 0x0

		public <>c__DisplayClass9_0() { }

		internal void <Remove>b__0() { }

	}

	private readonly List<Action> _commands; //Field offset: 0x0
	private readonly Dictionary<Int32, Int32> _idToIndex; //Field offset: 0x0
	private Int32[] _ids; //Field offset: 0x0
	protected T[] _components; //Field offset: 0x0
	private bool _hasCommands; //Field offset: 0x0
	protected int _count; //Field offset: 0x0

	protected System`1(int startCapacity = 2) { }

	public override void Add(int id, T component) { }

	private void AddEntity(int id, T component) { }

	private void Expand() { }

	public override void Remove(int id) { }

	private void RemoveEntity(int id) { }

	protected abstract void Tick(ITick tick) { }

	protected bool TryGetComponentIndex(int id, out int index) { }

	public override void Update(ITick tick) { }

}

