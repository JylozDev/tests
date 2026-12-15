namespace Models.Models.WeaponModel;

public class WeaponModel : IWeaponModel
{
	private readonly IInventoryItemModel _itemInHands; //Field offset: 0x10

	public override bool HasValue
	{
		 get { } //Length: 123
	}

	public override WeaponDescription Value
	{
		 get { } //Length: 193
	}

	public WeaponModel(IInventoryItemModel itemInHands) { }

	public override bool get_HasValue() { }

	public override WeaponDescription get_Value() { }

}

