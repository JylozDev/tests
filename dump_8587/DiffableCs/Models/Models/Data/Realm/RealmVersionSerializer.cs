namespace Models.Data.Realm;

public sealed class RealmVersionSerializer : BoundedPrimitiveSerializer<RealmVersion>
{
	public static readonly RealmVersionSerializer Instance; //Field offset: 0x0

	private static RealmVersionSerializer() { }

	private RealmVersionSerializer() { }

	public virtual bool TryReadBinary(IBinaryReadStream stream, out RealmVersion value) { }

	public virtual bool TryReadValue(IValue rawValue, out RealmVersion value) { }

	public virtual void WriteBinary(RealmVersion value, IBinaryWriteStream stream) { }

	public virtual void WriteValue(RealmVersion value, IStream stream) { }

}

