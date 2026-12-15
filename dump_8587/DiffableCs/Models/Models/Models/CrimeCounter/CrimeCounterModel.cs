namespace Models.Models.CrimeCounter;

public class CrimeCounterModel
{
	private readonly IPrimitiveData<Int32> _data; //Field offset: 0x10
	private readonly int _maxValue; //Field offset: 0x18

	public int Value
	{
		 get { } //Length: 70
	}

	public CrimeCounterModel(IPrimitiveData<Int32> data, int maxValue) { }

	public void Clear() { }

	public int get_Value() { }

	public void Inc(int amount) { }

	public void Set(int value) { }

}

