namespace Framework.Replication.Serializer.Binary.Diff;

[Nullable(0)]
[NullableContext(1)]
public class DiffBinarySerializer : IInDataObserverVisitor<DiffBinaryContext>, IDiffBinarySerializer
{
	private readonly IReplicationClock _clock; //Field offset: 0x10

	public DiffBinarySerializer(IReplicationClock clock) { }

	public override bool Diff(IDataObserverNode observer, IBinaryWriteStream stream, int sinceTick) { }

	private override void Framework.Replication.Visitor.DataObserver.IInDataObserverVisitor<Framework.Replication.Serializer.Binary.Diff.DiffBinaryContext>.Visit(IPrimitiveDataProvider dataProvider, DiffBinaryContext context) { }

	private override void Framework.Replication.Visitor.DataObserver.IInDataObserverVisitor<Framework.Replication.Serializer.Binary.Diff.DiffBinaryContext>.Visit(ICompositeDataObserverProvider dataProvider, DiffBinaryContext context) { }

	private override void Framework.Replication.Visitor.DataObserver.IInDataObserverVisitor<Framework.Replication.Serializer.Binary.Diff.DiffBinaryContext>.Visit(IDictionaryDataObserverProvider<TKey> dataProvider, DiffBinaryContext context) { }

	private override void Framework.Replication.Visitor.DataObserver.IInDataObserverVisitor<Framework.Replication.Serializer.Binary.Diff.DiffBinaryContext>.Visit(ISetDataObserverProvider<T> dataProvider, DiffBinaryContext context) { }

	private override void Framework.Replication.Visitor.DataObserver.IInDataObserverVisitor<Framework.Replication.Serializer.Binary.Diff.DiffBinaryContext>.Visit(IListDataObserverProvider dataProvider, DiffBinaryContext context) { }

	private static void WriteRemovedCount(int count, int capacity, IBinaryWriteStream stream) { }

}

