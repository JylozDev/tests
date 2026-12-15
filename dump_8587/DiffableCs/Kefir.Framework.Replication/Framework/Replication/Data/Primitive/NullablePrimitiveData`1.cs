namespace Framework.Replication.Data.Primitive;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class NullablePrimitiveData : BasePrimitiveData<T>
{

	public virtual bool IsDefault
	{
		 get { } //Length: 9
	}

	public NullablePrimitiveData`1(IPrimitiveSerializer<T> serializer) { }

	public virtual bool get_IsDefault() { }

	public virtual bool ReadBinary(IBinaryReadStream stream) { }

	public virtual bool TryReadValue(IValue rawValue) { }

	public virtual void WriteBinary(IBinaryWriteStream stream) { }

	public virtual void WriteValue(IStream stream) { }

}

