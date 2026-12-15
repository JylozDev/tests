namespace Framework.Replication.Serializer.Binary.Read;

[Nullable(0)]
[NullableContext(1)]
public class FromBinarySerializer : IInOutDataVisitor<IBinaryReadStream, Boolean>, IReadBinarySerializer
{

	public FromBinarySerializer() { }

	private override bool Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Core.BinaryStream.IBinaryReadStream,System.Boolean>.Visit(IPrimitiveDataProvider dataProvider, IBinaryReadStream stream) { }

	private override bool Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Core.BinaryStream.IBinaryReadStream,System.Boolean>.Visit(ICompositeDataProvider<T> dataProvider, IBinaryReadStream stream) { }

	private override bool Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Core.BinaryStream.IBinaryReadStream,System.Boolean>.Visit(IDictionaryDataProvider<TKey, TValue> dataProvider, IBinaryReadStream stream) { }

	private override bool Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Core.BinaryStream.IBinaryReadStream,System.Boolean>.Visit(ISetDataProvider<T> dataProvider, IBinaryReadStream stream) { }

	private override bool Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Core.BinaryStream.IBinaryReadStream,System.Boolean>.Visit(IListDataProvider<T> dataProvider, IBinaryReadStream stream) { }

	public override bool Read(IData data, IBinaryReadStream stream) { }

}

