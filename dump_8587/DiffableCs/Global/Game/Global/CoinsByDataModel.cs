namespace Game.Global;

public class CoinsByDataModel : ICoinsReadonlyModel
{
	private readonly IPrimitiveData<Int32> _coinsData; //Field offset: 0x10

	public override int Value
	{
		 get { } //Length: 70
	}

	public CoinsByDataModel(IPrimitiveData<Int32> coinsData) { }

	public override int get_Value() { }

}

