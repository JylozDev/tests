namespace Models.Models.CarControlOwner;

public class CarControlOwnerModel
{
	[CompilerGenerated]
	private CarControlOwnerDescription <OwnerType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private BattleCharacterModel <Driver>k__BackingField; //Field offset: 0x18

	public private BattleCharacterModel Driver
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CarControlOwnerDescription OwnerType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CarControlOwnerModel() { }

	[CompilerGenerated]
	public BattleCharacterModel get_Driver() { }

	[CompilerGenerated]
	public CarControlOwnerDescription get_OwnerType() { }

	[CompilerGenerated]
	private void set_Driver(BattleCharacterModel value) { }

	[CompilerGenerated]
	private void set_OwnerType(CarControlOwnerDescription value) { }

	public void SetDriver(BattleCharacterModel driver) { }

	public void SetEmpty() { }

	public void SetParkingSystem() { }

}

