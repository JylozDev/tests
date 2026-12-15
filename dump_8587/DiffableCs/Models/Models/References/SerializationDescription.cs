namespace Models.References;

public static class SerializationDescription
{
	public const int MTU = 1400; //Field offset: 0x0
	public const int VehicleWheelSpringLengthQuantizeRange = 127; //Field offset: 0x0
	private const int VehicleWheelSlipRatioQuantizeBits = 7; //Field offset: 0x0
	public const int VehicleWheelSlipRatioQuantizeRange = 127; //Field offset: 0x0
	private const int VehicleWheelSlipAngleQuantizeBits = 7; //Field offset: 0x0
	public const int VehicleWheelSlipAngleQuantizeRange = 127; //Field offset: 0x0
	private const int BreakableColliderHitLocalPositionQuantizeBits = 7; //Field offset: 0x0
	public const int BreakableColliderHitLocalPositionQuantizeRange = 127; //Field offset: 0x0
	private const int BreakableColliderHitLocalDirectionQuantizeBits = 7; //Field offset: 0x0
	public const int BreakableColliderHitLocalDirectionQuantizeRange = 127; //Field offset: 0x0
	public const int VehicleDirtLevelQuantizeRange = 127; //Field offset: 0x0
	private const int AnimatorNativeMotionTimeValueQuantizeBits = 7; //Field offset: 0x0
	public const int AnimatorNativeMotionTimeValueQuantizeRange = 127; //Field offset: 0x0
	public const int ClanBattleBetMaxValue = 2147483647; //Field offset: 0x0
	public const int DatasetIdLength = 255; //Field offset: 0x0
	public const int DatasetDataKeyLength = 255; //Field offset: 0x0
	public const int EOSProductUserIdLength = 32; //Field offset: 0x0
	public const int EOSJWTLength = 8192; //Field offset: 0x0
	public const int EOSClientBaseUrlLength = 1024; //Field offset: 0x0
	public const int EOSRoomTokenLength = 4096; //Field offset: 0x0
	public const int EOSClientViolationTypeMaxValue = 31; //Field offset: 0x0
	public const int EOSAntiCheatMessageLength = 512; //Field offset: 0x0
	public const int EOSSecurityViolationDetailsLength = 256; //Field offset: 0x0
	public const int ClanIdLength = 36; //Field offset: 0x0
	private const int VehicleWheelSpringLengthQuantizeBits = 7; //Field offset: 0x0
	public const int ReasonMaxLength = 500; //Field offset: 0x0
	public const int PrivateIdLength = 36; //Field offset: 0x0
	public const int IpAddressLength = 45; //Field offset: 0x0
	public const int MaxCargoCumulativePoints = 100; //Field offset: 0x0
	public const int MaxCargoCount = 60; //Field offset: 0x0
	public const int MaxGrenadeCount = 40; //Field offset: 0x0
	public static readonly int MaxStoragesCount; //Field offset: 0x0
	public const int RequestIdMaxValue = 2147483647; //Field offset: 0x0
	public const long PublicIdMaxValue = 17179869184; //Field offset: 0x0
	public const int MaxHealth = 1000; //Field offset: 0x0
	public const int SettlementDatabaseIdLength = 36; //Field offset: 0x0
	public const int MaxDamageAmount = 1000; //Field offset: 0x0
	public const int BattleSlotVersionMaxValue = 2147483647; //Field offset: 0x0
	public const int BattleRoomLength = 128; //Field offset: 0x0
	public const int ReplicateDataMaxLength = 2147483647; //Field offset: 0x0
	public const int PortMaxValue = 65535; //Field offset: 0x0
	public const int GuidBytesLength = 16; //Field offset: 0x0
	public const int PartyIdLength = 128; //Field offset: 0x0
	public const int HostLength = 128; //Field offset: 0x0
	public const int TokenLength = 64; //Field offset: 0x0
	public static readonly int MaxPlotContainerCount; //Field offset: 0x4
	public static readonly int MaxPlotKinematicObjectsControllersCount; //Field offset: 0x8
	public static readonly int MaxCargoOpenWorkbenchSlotsCount; //Field offset: 0xC
	public static readonly int MaxSettlementCashCount; //Field offset: 0x10
	public static readonly int MaxRaidIdLength; //Field offset: 0x14
	public static readonly int MaxCarUpgradeSlotsCount; //Field offset: 0x18
	public static readonly int MaxDetentionPoints; //Field offset: 0x1C
	public static readonly int MaxItemAmountNotified; //Field offset: 0x20

	public static int ClanBattlePeriodMax
	{
		 get { } //Length: 79
	}

	public static int MaxBuilderLootCount
	{
		 get { } //Length: 162
	}

	public static int MaxPlotBuildingDefenseBlocksCount
	{
		 get { } //Length: 209
	}

	public static int MaxPlotCarTrunksCount
	{
		 get { } //Length: 317
	}

	public static int MaxPlotCount
	{
		 get { } //Length: 157
	}

	public static int MaxPlotCryptoWorkbenchCount
	{
		 get { } //Length: 308
	}

	public static int MaxPlotFurnitureLootCount
	{
		 get { } //Length: 68
	}

	public static int MaxPlotHelicopterTrunksCount
	{
		 get { } //Length: 353
	}

	public static int MaxSlotsCount
	{
		 get { } //Length: 487
	}

	public static int RealmMaxClansCount
	{
		 get { } //Length: 80
	}

	private static SerializationDescription() { }

	public static int get_ClanBattlePeriodMax() { }

	public static int get_MaxBuilderLootCount() { }

	public static int get_MaxPlotBuildingDefenseBlocksCount() { }

	public static int get_MaxPlotCarTrunksCount() { }

	public static int get_MaxPlotCount() { }

	public static int get_MaxPlotCryptoWorkbenchCount() { }

	public static int get_MaxPlotFurnitureLootCount() { }

	public static int get_MaxPlotHelicopterTrunksCount() { }

	public static int get_MaxSlotsCount() { }

	public static int get_RealmMaxClansCount() { }

}

