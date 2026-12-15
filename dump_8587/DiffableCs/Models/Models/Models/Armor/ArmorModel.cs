namespace Models.Models.Armor;

public class ArmorModel
{
	private readonly EquipSlotDescription _equipSlot; //Field offset: 0x10
	private readonly IEquipSlotModel _bodyArmorSlotModel; //Field offset: 0x18
	private readonly IAmmoModel _amountModel; //Field offset: 0x20
	private readonly EquipSlotsDelaysModel _equipSlotsDelays; //Field offset: 0x28

	public int Amount
	{
		 get { } //Length: 70
	}

	public ArmorDescription Armor
	{
		 get { } //Length: 128
	}

	public ArmorModel(IEquipSlotModel bodyArmorSlotModel, IAmmoModel ammo, EquipSlotsDelaysModel equipSlotsDelays) { }

	public void Damage(int damage) { }

	public int get_Amount() { }

	public ArmorDescription get_Armor() { }

	public bool HasArmor(long now) { }

	public bool HasArmorItem(long now) { }

	public bool IsBroken(long now) { }

	private bool IsEquipSlotDelayActive(long now) { }

	public void Restore(int segmentsCount) { }

}

