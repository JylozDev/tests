namespace Models.Models.EquipSlotsDelays;

public class EquipSlotsDelaysModel
{
	private readonly EquipSlotsDelaysData _data; //Field offset: 0x10

	public EquipSlotsDelaysModel(EquipSlotsDelaysData data) { }

	public long GetDelayEndTs(EquipSlotDelayDescription description) { }

	public bool IsDelayActive(long now, EquipSlotDelayDescription description) { }

	public void Set(long now, EquipSlotDelayDescription description) { }

	public void Unset(EquipSlotDelayDescription description) { }

}

