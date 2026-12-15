namespace Models.References.Cop;

[BinarySerializable]
public class CopConfig
{
	[CompilerGenerated]
	private readonly long <ArrestLootTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <ArrestCargoExchangerTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <ArrestRobberLootCostModifier>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <ArrestRobberCharacterCostModifier>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <ArrestCargoExchangerCashModifier>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <ArrestCopLootReward>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly int <ArrestRobberLootBaseReward>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <ArrestVehicleLootBaseReward>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <KilledRobberEquipCostPercentToCopReward>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly float <AoeRewardRadius>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly float <AoeRewardSqrRadius>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly long <RefillEquipTime>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly long <ChangeRoleCooldown>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <SalaryLimit>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly long <ArrestCashLootNodeTime>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly float <ArrestCashLootNodeRewardModifier>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly long <CopDamageRegistrationTimeout>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly float <CopDamageToKnockedOutRobberModifier>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly long <CopCryBuffTime>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly float <CopCryBuffModifier>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly long <CopSirenBuffTime>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly float <CopSirenBuffModifier>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly int <CopSirenRadius>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	private readonly int <CopSirenSqrRadius>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly long <CopReinforcementBuffTime>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly float <CopReinforcementBuffModifier>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly Lazy<HashSet`1<CopPresetDescription>> <CopReinforcementFreePresetsLazy>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly Func<CopPresetDescription> <CopReinforcementDefaultPresetFunc>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <PoliceRadioItemFunc>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IReadOnlyList<CopDefaultPresetStage> <DefaultPresetStages>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly int <KillRobberReward>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly int <ArrestRobberReward>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	private readonly long <RespawnImmuneTime>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly long <CopRecruitingReadyCheckDuration>k__BackingField; //Field offset: 0xE8

	public float AoeRewardRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float AoeRewardSqrRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float ArrestCargoExchangerCashModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long ArrestCargoExchangerTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float ArrestCashLootNodeRewardModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long ArrestCashLootNodeTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ArrestCopLootReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long ArrestLootTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float ArrestRobberCharacterCostModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int ArrestRobberLootBaseReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float ArrestRobberLootCostModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int ArrestRobberReward
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int ArrestVehicleLootBaseReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long ChangeRoleCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float CopCryBuffModifier
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public long CopCryBuffTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long CopDamageRegistrationTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float CopDamageToKnockedOutRobberModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long CopRecruitingReadyCheckDuration
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float CopReinforcementBuffModifier
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public long CopReinforcementBuffTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CopPresetDescription CopReinforcementDefaultPreset
	{
		 get { } //Length: 40
	}

	public Func<CopPresetDescription> CopReinforcementDefaultPresetFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HashSet<CopPresetDescription> CopReinforcementFreePresets
	{
		 get { } //Length: 71
	}

	public Lazy<HashSet`1<CopPresetDescription>> CopReinforcementFreePresetsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float CopSirenBuffModifier
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public long CopSirenBuffTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int CopSirenRadius
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int CopSirenSqrRadius
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public IReadOnlyList<CopDefaultPresetStage> DefaultPresetStages
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float KilledRobberEquipCostPercentToCopReward
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int KillRobberReward
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public InventoryItemDescription PoliceRadioItem
	{
		 get { } //Length: 40
	}

	public Func<InventoryItemDescription> PoliceRadioItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long RefillEquipTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long RespawnImmuneTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int SalaryLimit
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CopConfig(long arrestLootTime, long arrestCargoExchangerTime, float arrestRobberLootCostModifier, float arrestRobberCharacterCostModifier, float arrestCargoExchangerCashModifier, int arrestCopLootReward, int arrestRobberLootBaseReward, int arrestVehicleLootBaseReward, float killedRobberEquipCostPercentToCopReward, float aoeRewardRadius, long refillEquipTime, long changeRoleCooldown, int salaryLimit, long arrestCashLootNodeTime, float arrestCashLootNodeRewardModifier, long copDamageRegistrationTimeout, Func<InventoryItemDescription> policeRadioItemFunc, IReadOnlyList<CopDefaultPresetStage> defaultPresetStages, int killRobberReward, int arrestRobberReward, long copCryBuffTime, float copCryBuffModifier, long copSirenBuffTime, float copSirenBuffModifier, int copSirenRadius, int copSirenSqrRadius, float copDamageToKnockedOutRobberModifier, long respawnImmuneTime, long copReinforcementBuffTime, float copReinforcementBuffModifier, Lazy<HashSet`1<CopPresetDescription>> copReinforcementFreePresetsLazy, Func<CopPresetDescription> copReinforcementDefaultPresetFunc, long copRecruitingReadyCheckDuration) { }

	[CompilerGenerated]
	public float get_AoeRewardRadius() { }

	[CompilerGenerated]
	public float get_AoeRewardSqrRadius() { }

	[CompilerGenerated]
	public float get_ArrestCargoExchangerCashModifier() { }

	[CompilerGenerated]
	public long get_ArrestCargoExchangerTime() { }

	[CompilerGenerated]
	public float get_ArrestCashLootNodeRewardModifier() { }

	[CompilerGenerated]
	public long get_ArrestCashLootNodeTime() { }

	[CompilerGenerated]
	public int get_ArrestCopLootReward() { }

	[CompilerGenerated]
	public long get_ArrestLootTime() { }

	[CompilerGenerated]
	public float get_ArrestRobberCharacterCostModifier() { }

	[CompilerGenerated]
	public int get_ArrestRobberLootBaseReward() { }

	[CompilerGenerated]
	public float get_ArrestRobberLootCostModifier() { }

	[CompilerGenerated]
	public int get_ArrestRobberReward() { }

	[CompilerGenerated]
	public int get_ArrestVehicleLootBaseReward() { }

	[CompilerGenerated]
	public long get_ChangeRoleCooldown() { }

	[CompilerGenerated]
	public float get_CopCryBuffModifier() { }

	[CompilerGenerated]
	public long get_CopCryBuffTime() { }

	[CompilerGenerated]
	public long get_CopDamageRegistrationTimeout() { }

	[CompilerGenerated]
	public float get_CopDamageToKnockedOutRobberModifier() { }

	[CompilerGenerated]
	public long get_CopRecruitingReadyCheckDuration() { }

	[CompilerGenerated]
	public float get_CopReinforcementBuffModifier() { }

	[CompilerGenerated]
	public long get_CopReinforcementBuffTime() { }

	public CopPresetDescription get_CopReinforcementDefaultPreset() { }

	[CompilerGenerated]
	public Func<CopPresetDescription> get_CopReinforcementDefaultPresetFunc() { }

	public HashSet<CopPresetDescription> get_CopReinforcementFreePresets() { }

	[CompilerGenerated]
	public Lazy<HashSet`1<CopPresetDescription>> get_CopReinforcementFreePresetsLazy() { }

	[CompilerGenerated]
	public float get_CopSirenBuffModifier() { }

	[CompilerGenerated]
	public long get_CopSirenBuffTime() { }

	[CompilerGenerated]
	public int get_CopSirenRadius() { }

	[CompilerGenerated]
	public int get_CopSirenSqrRadius() { }

	[CompilerGenerated]
	public IReadOnlyList<CopDefaultPresetStage> get_DefaultPresetStages() { }

	[CompilerGenerated]
	public float get_KilledRobberEquipCostPercentToCopReward() { }

	[CompilerGenerated]
	public int get_KillRobberReward() { }

	public InventoryItemDescription get_PoliceRadioItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_PoliceRadioItemFunc() { }

	[CompilerGenerated]
	public long get_RefillEquipTime() { }

	[CompilerGenerated]
	public long get_RespawnImmuneTime() { }

	[CompilerGenerated]
	public int get_SalaryLimit() { }

}

