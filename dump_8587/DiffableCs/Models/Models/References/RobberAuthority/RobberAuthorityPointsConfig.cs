namespace Models.References.RobberAuthority;

[BinarySerializable]
public class RobberAuthorityPointsConfig
{
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <StealItemPoints>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <UnlockObjectPoints>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <UnlockContainerPoints>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <BreakColliderPoints>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <LootNodePoints>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <HackSecurityPanelPoints>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <BreakCameraPoints>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <InterruptArrestingPoints>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> <DamagePoints>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> <KillPoints>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <ShotPoints>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <FragExplosionPoints>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> <KnockoutPoints>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IReadOnlyList<Single> <SalePointModifiers>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IReadOnlyList<Single> <CargoExchangePointsModifiers>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IReadOnlyList<Single> <ResolveEventPointModifiers>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <SetDrillPoints>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <BreachTrunkPoints>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <ChargeCumulativeItemPoints>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <GetAccessPoints>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly Func<RobberAuthorityLevelDescription> <InitialLevelFunc>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<Int32, RobberAuthorityLevelDescription>> <StartLevelByPartySizeLazy>k__BackingField; //Field offset: 0xB8

	public IReadOnlyList<Int32> BreachTrunkPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<Int32> BreakCameraPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32> BreakColliderPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Single> CargoExchangePointsModifiers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<Int32> ChargeCumulativeItemPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> DamagePoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32> FragExplosionPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32> GetAccessPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<Int32> HackSecurityPanelPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RobberAuthorityLevelDescription InitialLevel
	{
		 get { } //Length: 40
	}

	public Func<RobberAuthorityLevelDescription> InitialLevelFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<Int32> InterruptArrestingPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> KillPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> KnockoutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32> LootNodePoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Single> ResolveEventPointModifiers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<Single> SalePointModifiers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32> SetDrillPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<Int32> ShotPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, RobberAuthorityLevelDescription> StartLevelByPartySize
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyDictionary`2<Int32, RobberAuthorityLevelDescription>> StartLevelByPartySizeLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<Int32> StealItemPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32> UnlockContainerPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32> UnlockObjectPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RobberAuthorityPointsConfig(IReadOnlyList<Int32> stealItemPoints, IReadOnlyList<Int32> unlockObjectPoints, IReadOnlyList<Int32> unlockContainerPoints, IReadOnlyList<Int32> breakColliderPoints, IReadOnlyList<Int32> lootNodePoints, IReadOnlyList<Int32> hackSecurityPanelPoints, IReadOnlyList<Int32> breakCameraPoints, IReadOnlyList<Int32> interruptArrestingPoints, Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> damagePoints, Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> killPoints, IReadOnlyList<Int32> shotPoints, IReadOnlyList<Int32> fragExplosionPoints, Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> knockoutPoints, IReadOnlyList<Single> salePointModifiers, IReadOnlyList<Single> cargoExchangePointsModifiers, IReadOnlyList<Single> resolveEventPointModifiers, IReadOnlyList<Int32> setDrillPoints, IReadOnlyList<Int32> breachTrunkPoints, IReadOnlyList<Int32> chargeCumulativeItemPoints, IReadOnlyList<Int32> getAccessPoints, Func<RobberAuthorityLevelDescription> initialLevelFunc, Lazy<IReadOnlyDictionary`2<Int32, RobberAuthorityLevelDescription>> startLevelByPartySizeLazy) { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_BreachTrunkPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_BreakCameraPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_BreakColliderPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Single> get_CargoExchangePointsModifiers() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_ChargeCumulativeItemPoints() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> get_DamagePoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_FragExplosionPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_GetAccessPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_HackSecurityPanelPoints() { }

	public RobberAuthorityLevelDescription get_InitialLevel() { }

	[CompilerGenerated]
	public Func<RobberAuthorityLevelDescription> get_InitialLevelFunc() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_InterruptArrestingPoints() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> get_KillPoints() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, IReadOnlyList`1<Int32>>> get_KnockoutPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_LootNodePoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Single> get_ResolveEventPointModifiers() { }

	[CompilerGenerated]
	public IReadOnlyList<Single> get_SalePointModifiers() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_SetDrillPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_ShotPoints() { }

	public IReadOnlyDictionary<Int32, RobberAuthorityLevelDescription> get_StartLevelByPartySize() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<Int32, RobberAuthorityLevelDescription>> get_StartLevelByPartySizeLazy() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_StealItemPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_UnlockContainerPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_UnlockObjectPoints() { }

}

