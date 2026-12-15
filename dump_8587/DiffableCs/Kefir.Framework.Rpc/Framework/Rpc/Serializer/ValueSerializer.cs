namespace Framework.Rpc.Serializer;

[Nullable(0)]
[NullableContext(1)]
public class ValueSerializer : ISerializer<IValue>
{
	private readonly IFormat _format; //Field offset: 0x10
	private readonly ArrayBufferWriter<Byte> _buffer; //Field offset: 0x18

	public ValueSerializer(IFormat format) { }

	public override void Put(IValue value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out IValue value) { }

}

