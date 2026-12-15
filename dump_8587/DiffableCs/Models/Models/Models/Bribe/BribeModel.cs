namespace Models.Models.Bribe;

public class BribeModel
{
	private readonly IPrimitiveData<Int32> _coinsAmount; //Field offset: 0x10

	public int CoinsAmount
	{
		 get { } //Length: 70
	}

	public bool HasOffer
	{
		 get { } //Length: 76
	}

	public BribeModel(IPrimitiveData<Int32> coinsAmount) { }

	public void Clear() { }

	public int get_CoinsAmount() { }

	public bool get_HasOffer() { }

	public void Increase(int coinsAmount) { }

}

