namespace Framework.Replication.Data.Primitive;

[NullableContext(2)]
public interface IPrimitiveData : IData
{

	public T Value
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public T get_Value() { }

	public void set_Value(T value) { }

}

