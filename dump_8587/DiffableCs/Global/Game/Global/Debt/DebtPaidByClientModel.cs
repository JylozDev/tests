namespace Game.Global.Debt;

public class DebtPaidByClientModel
{
	private readonly IPrimitiveData<Boolean> _isDebtPaidData; //Field offset: 0x10

	public bool Value
	{
		 get { } //Length: 70
	}

	public DebtPaidByClientModel(IPrimitiveData<Boolean> isDebtPaidData) { }

	public bool get_Value() { }

}

