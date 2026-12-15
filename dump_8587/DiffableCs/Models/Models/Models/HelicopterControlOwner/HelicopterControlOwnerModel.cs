namespace Models.Models.HelicopterControlOwner;

public class HelicopterControlOwnerModel
{
	[CompilerGenerated]
	private HelicopterControlOwnerDescription <OwnerType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private BattleCharacterModel <Driver>k__BackingField; //Field offset: 0x18

	public private BattleCharacterModel Driver
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private HelicopterControlOwnerDescription OwnerType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public HelicopterControlOwnerModel() { }

	[CompilerGenerated]
	public BattleCharacterModel get_Driver() { }

	[CompilerGenerated]
	public HelicopterControlOwnerDescription get_OwnerType() { }

	[CompilerGenerated]
	private void set_Driver(BattleCharacterModel value) { }

	[CompilerGenerated]
	private void set_OwnerType(HelicopterControlOwnerDescription value) { }

	public void SetDriver(BattleCharacterModel driver) { }

	public void SetEmpty() { }

}

