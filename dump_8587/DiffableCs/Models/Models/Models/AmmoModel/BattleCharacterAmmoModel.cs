namespace Models.Models.AmmoModel;

public class BattleCharacterAmmoModel : IAmmoModel
{
	private readonly IPrimitiveData<Int32> _amountData; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _hasArmor; //Field offset: 0x18

	public override int Value
	{
		 get { } //Length: 70
		 set { } //Length: 187
	}

	public BattleCharacterAmmoModel(IPrimitiveData<Int32> amountData, IPrimitiveData<Boolean> hasArmor) { }

	public override int get_Value() { }

	public override void set_Value(int value) { }

}

