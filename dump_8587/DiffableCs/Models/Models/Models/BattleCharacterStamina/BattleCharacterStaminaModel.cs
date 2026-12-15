namespace Models.Models.BattleCharacterStamina;

public class BattleCharacterStaminaModel
{
	private readonly TimestampData _directionChangeTs; //Field offset: 0x10
	private readonly IPrimitiveData<Int32> _directionChangeAmount; //Field offset: 0x18
	private readonly IPrimitiveData<Boolean> _decreaseDirection; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BattleCharacterStaminaConfig <Config>k__BackingField; //Field offset: 0x28

	public BattleCharacterStaminaConfig Config
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool DecreaseDirection
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public int DirectionChangeAmount
	{
		 get { } //Length: 70
		 set { } //Length: 71
	}

	public long DirectionChangeTs
	{
		 get { } //Length: 61
		 set { } //Length: 73
	}

	public BattleCharacterStaminaModel(BattleCharacterStaminaConfig config, TimestampData directionChangeTs, IPrimitiveData<Int32> directionChangeAmount, IPrimitiveData<Boolean> decreaseDirection) { }

	[CompilerGenerated]
	public BattleCharacterStaminaConfig get_Config() { }

	public bool get_DecreaseDirection() { }

	public int get_DirectionChangeAmount() { }

	public long get_DirectionChangeTs() { }

	public void set_DecreaseDirection(bool value) { }

	public void set_DirectionChangeAmount(int value) { }

	public void set_DirectionChangeTs(long value) { }

}

