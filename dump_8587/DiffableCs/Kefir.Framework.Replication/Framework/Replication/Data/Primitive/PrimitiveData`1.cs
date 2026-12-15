namespace Framework.Replication.Data.Primitive;

public class PrimitiveData : BasePrimitiveData<T>
{
	private readonly T _defaultValue; //Field offset: 0x0

	public virtual bool IsDefault
	{
		 get { } //Length: 89
	}

	public PrimitiveData`1(IPrimitiveSerializer<T> serializer, T defaultValue = null) { }

	public virtual bool get_IsDefault() { }

	[NullableContext(1)]
	public virtual bool ReadBinary(IBinaryReadStream stream) { }

	[NullableContext(1)]
	public virtual bool TryReadValue(IValue rawValue) { }

	[NullableContext(1)]
	public virtual void WriteBinary(IBinaryWriteStream stream) { }

	[NullableContext(1)]
	public virtual void WriteValue(IStream stream) { }

}

