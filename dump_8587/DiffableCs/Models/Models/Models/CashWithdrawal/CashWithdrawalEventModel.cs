namespace Models.Models.CashWithdrawal;

public class CashWithdrawalEventModel
{
	private readonly IPrimitiveData<Boolean> _data; //Field offset: 0x10
	private long _tickIndex; //Field offset: 0x18

	public bool Value
	{
		 get { } //Length: 70
	}

	public CashWithdrawalEventModel(IPrimitiveData<Boolean> data) { }

	public bool get_Value() { }

	public void Toggle(long tickIndex) { }

}

