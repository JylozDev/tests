namespace Models.References.Character;

[BinarySerializable]
public class BattleCharacterStaminaConfig
{
	[CompilerGenerated]
	private readonly int <WasteSpeedPerSecond>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <RecoverySpeedPerSecond>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly long <RecoveryDelay>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <DamagePerSecond>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <MaxAmount>k__BackingField; //Field offset: 0x24

	public int DamagePerSecond
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long RecoveryDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RecoverySpeedPerSecond
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int WasteSpeedPerSecond
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public BattleCharacterStaminaConfig(int wasteSpeedPerSecond, int recoverySpeedPerSecond, long recoveryDelay, int damagePerSecond, int maxAmount) { }

	[CompilerGenerated]
	public int get_DamagePerSecond() { }

	[CompilerGenerated]
	public int get_MaxAmount() { }

	[CompilerGenerated]
	public long get_RecoveryDelay() { }

	[CompilerGenerated]
	public int get_RecoverySpeedPerSecond() { }

	[CompilerGenerated]
	public int get_WasteSpeedPerSecond() { }

}

