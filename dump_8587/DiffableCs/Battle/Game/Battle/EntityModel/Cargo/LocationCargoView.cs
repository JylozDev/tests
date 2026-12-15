namespace Game.Battle.EntityModel.Cargo;

public class LocationCargoView
{
	[SerializeField]
	public int EntityId; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private CargoSlotView <Slot>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private CargoView <Cargo>k__BackingField; //Field offset: 0x20

	public private CargoView Cargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CargoSlotView Slot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LocationCargoView(int entityId, CargoSlotView slot, CargoView cargo) { }

	[CompilerGenerated]
	public CargoView get_Cargo() { }

	[CompilerGenerated]
	public CargoSlotView get_Slot() { }

	[CompilerGenerated]
	private void set_Cargo(CargoView value) { }

	[CompilerGenerated]
	private void set_Slot(CargoSlotView value) { }

}

