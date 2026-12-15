namespace Models.Models.ImprisonmentYears;

public class ImprisonmentYearsModel
{
	private readonly IPrimitiveData<Int32> _value; //Field offset: 0x10

	public int Value
	{
		 get { } //Length: 70
	}

	public ImprisonmentYearsModel(IPrimitiveData<Int32> value) { }

	public void Clear() { }

	public int get_Value() { }

	public void Inc(int amount) { }

	public void Set(int value) { }

}

