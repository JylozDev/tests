namespace Game.Battle;

public class CargoTooltipContext : ITooltipContext
{
	public CargoInventorySlotModel CargoSlotModel; //Field offset: 0x10

	public CargoTooltipContext(CargoInventorySlotModel cargoSlotModel) { }

	public virtual string ToString() { }

}

