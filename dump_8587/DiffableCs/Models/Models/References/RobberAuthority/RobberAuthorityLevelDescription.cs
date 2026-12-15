namespace Models.References.RobberAuthority;

[BinarySerializable]
public class RobberAuthorityLevelDescription : EnumItem
{
	[CompilerGenerated]
	private readonly Func<RobberAuthorityLevelDescription> <NextLevelFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <PointsRequired>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <ExchangeCargoRevenueAdditiveModifier>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <SellLootRevenueAdditiveModifier>k__BackingField; //Field offset: 0x30

	public float ExchangeCargoRevenueAdditiveModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public bool IsMaxLevel
	{
		 get { } //Length: 43
	}

	public RobberAuthorityLevelDescription NextLevel
	{
		 get { } //Length: 37
	}

	public Func<RobberAuthorityLevelDescription> NextLevelFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int PointsRequired
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float SellLootRevenueAdditiveModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public RobberAuthorityLevelDescription(string id, int index, Func<RobberAuthorityLevelDescription> nextLevelFunc, int pointsRequired, float exchangeCargoRevenueAdditiveModifier, float sellLootRevenueAdditiveModifier) { }

	[CompilerGenerated]
	public float get_ExchangeCargoRevenueAdditiveModifier() { }

	public bool get_IsMaxLevel() { }

	public RobberAuthorityLevelDescription get_NextLevel() { }

	[CompilerGenerated]
	public Func<RobberAuthorityLevelDescription> get_NextLevelFunc() { }

	[CompilerGenerated]
	public int get_PointsRequired() { }

	[CompilerGenerated]
	public float get_SellLootRevenueAdditiveModifier() { }

}

