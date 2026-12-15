namespace Framework.Rpc.Serializer;

public class UnitSerializer : ISerializer<Unit>
{

	public UnitSerializer() { }

	[NullableContext(1)]
	public override void Put(Unit value, IBinaryWriteStream stream) { }

	[NullableContext(1)]
	public override bool TryGet(IBinaryReadStream stream, out Unit value) { }

}

