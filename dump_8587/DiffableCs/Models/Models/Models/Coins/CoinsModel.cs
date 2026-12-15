namespace Models.Models.Coins;

public class CoinsModel
{
	private readonly IPrimitiveData<Int32> _coinsData; //Field offset: 0x10
	private readonly int _maxCount; //Field offset: 0x18

	public int Value
	{
		 get { } //Length: 70
	}

	public CoinsModel(IPrimitiveData<Int32> coinsData, int maxCount) { }

	public void Clear() { }

	public void Dec(int amount) { }

	public int get_Value() { }

	public void Inc(int count) { }

	private void Inc(IPrimitiveData<Int32> data, int count) { }

	public void Init(int amount) { }

}

