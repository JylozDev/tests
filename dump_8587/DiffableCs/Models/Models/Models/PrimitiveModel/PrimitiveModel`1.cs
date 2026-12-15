namespace Models.Models.PrimitiveModel;

public class PrimitiveModel : IPrimitiveModel<T>
{
	private readonly IPrimitiveData<T> _data; //Field offset: 0x0

	public override T Value
	{
		 get { } //Length: 69
		 set { } //Length: 193
	}

	public PrimitiveModel`1(IPrimitiveData<T> data) { }

	public override T get_Value() { }

	public override void set_Value(T value) { }

}

