namespace Framework.Replication.Serializer.Binary.Write;

[Nullable(0)]
[NullableContext(1)]
public class WriteBinarySerializer : IInDataVisitor<IBinaryWriteStream>, IWriteBinarySerializer
{

	public WriteBinarySerializer() { }

	private override void Framework.Replication.Visitor.Data.IInDataVisitor<Framework.Core.BinaryStream.IBinaryWriteStream>.Visit(IPrimitiveDataProvider dataProvider, IBinaryWriteStream stream) { }

	private override void Framework.Replication.Visitor.Data.IInDataVisitor<Framework.Core.BinaryStream.IBinaryWriteStream>.Visit(ICompositeDataProvider<T> dataProvider, IBinaryWriteStream stream) { }

	private override void Framework.Replication.Visitor.Data.IInDataVisitor<Framework.Core.BinaryStream.IBinaryWriteStream>.Visit(IDictionaryDataProvider<TKey, TValue> dataProvider, IBinaryWriteStream stream) { }

	private override void Framework.Replication.Visitor.Data.IInDataVisitor<Framework.Core.BinaryStream.IBinaryWriteStream>.Visit(ISetDataProvider<T> dataProvider, IBinaryWriteStream stream) { }

	private override void Framework.Replication.Visitor.Data.IInDataVisitor<Framework.Core.BinaryStream.IBinaryWriteStream>.Visit(IListDataProvider<T> dataProvider, IBinaryWriteStream stream) { }

	public override void Write(IData data, IBinaryWriteStream stream) { }

}

