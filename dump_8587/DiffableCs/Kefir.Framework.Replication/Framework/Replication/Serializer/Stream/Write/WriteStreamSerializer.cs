namespace Framework.Replication.Serializer.Stream.Write;

[Nullable(0)]
[NullableContext(1)]
public class WriteStreamSerializer : IOutDataVisitor<Int32>, IInDataVisitor<IStream>, IWriteStreamSerializer
{
	private readonly List<Int32> _flags; //Field offset: 0x10
	private int _cursor; //Field offset: 0x18

	public WriteStreamSerializer() { }

	private override void Framework.Replication.Visitor.Data.IInDataVisitor<Framework.Value.Stream.IStream>.Visit(IPrimitiveDataProvider dataProvider, IStream stream) { }

	private override void Framework.Replication.Visitor.Data.IInDataVisitor<Framework.Value.Stream.IStream>.Visit(ICompositeDataProvider<T> dataProvider, IStream stream) { }

	private override void Framework.Replication.Visitor.Data.IInDataVisitor<Framework.Value.Stream.IStream>.Visit(IDictionaryDataProvider<TKey, TValue> dataProvider, IStream stream) { }

	private override void Framework.Replication.Visitor.Data.IInDataVisitor<Framework.Value.Stream.IStream>.Visit(ISetDataProvider<T> dataProvider, IStream stream) { }

	private override void Framework.Replication.Visitor.Data.IInDataVisitor<Framework.Value.Stream.IStream>.Visit(IListDataProvider<T> dataProvider, IStream stream) { }

	private override int Framework.Replication.Visitor.Data.IOutDataVisitor<System.Int32>.Visit(IPrimitiveDataProvider dataProvider) { }

	private override int Framework.Replication.Visitor.Data.IOutDataVisitor<System.Int32>.Visit(ICompositeDataProvider<T> dataProvider) { }

	private override int Framework.Replication.Visitor.Data.IOutDataVisitor<System.Int32>.Visit(IDictionaryDataProvider<TKey, TValue> dataProvider) { }

	private override int Framework.Replication.Visitor.Data.IOutDataVisitor<System.Int32>.Visit(ISetDataProvider<T> dataProvider) { }

	private override int Framework.Replication.Visitor.Data.IOutDataVisitor<System.Int32>.Visit(IListDataProvider<T> dataProvider) { }

	public override void Write(IData data, IStream stream) { }

	private void WriteItem(T data, IStream stream) { }

}

