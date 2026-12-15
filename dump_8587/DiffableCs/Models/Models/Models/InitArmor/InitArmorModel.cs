namespace Models.Models.InitArmor;

public class InitArmorModel
{
	private readonly IPrimitiveData<Boolean> _hasArmorData; //Field offset: 0x10
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x18

	public InitArmorModel(ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData`1<Int32>> data, IPrimitiveData<Boolean> hasArmorData) { }

	private static IPrimitiveData<Int32> GetAmountModel(ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData`1<Int32>> data) { }

	public void Init() { }

}

