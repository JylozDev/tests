namespace Framework.Replication.Provider.DataObserver.Dictionary;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct RemovedKey
{
	public readonly T Key; //Field offset: 0x0
	public readonly int Tick; //Field offset: 0x0

	public RemovedKey`1(T key, int tick) { }

}

