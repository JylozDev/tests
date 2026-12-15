namespace Models.Messages;

public class CheatSpawnBotMessage : Message
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<BotMoveDirectionInputData> <>9__27_0; //Field offset: 0x8
		public static Func<BotMoveDirectionInputData, BotMoveDirectionInput> <>9__75_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal BotMoveDirectionInputData <.ctor>b__27_0() { }

		internal BotMoveDirectionInput <get_BotMoveDirectionInputs>b__75_0(BotMoveDirectionInputData x) { }

	}

	private readonly IPrimitiveData<InventoryItemDescription> _firstWeaponItem; //Field offset: 0x20
	private readonly IPrimitiveData<WeaponSkinDescription> _firstWeaponSkin; //Field offset: 0x28
	private readonly IPrimitiveData<InventoryItemDescription> _secondWeaponItem; //Field offset: 0x30
	private readonly IPrimitiveData<WeaponSkinDescription> _secondWeaponSkin; //Field offset: 0x38
	private readonly IPrimitiveData<InventoryItemDescription> _throwingItem; //Field offset: 0x40
	private readonly IPrimitiveData<CargoDescription> _cargoDescription; //Field offset: 0x48
	private readonly IPrimitiveData<Vector3> _position; //Field offset: 0x50
	private readonly IPrimitiveData<Single> _rotationY; //Field offset: 0x58
	private readonly IPrimitiveData<Int64> _flags; //Field offset: 0x60
	private readonly IPrimitiveData<PlayerRoleDescription> _role; //Field offset: 0x68
	private readonly IPrimitiveData<CarDescription> _car; //Field offset: 0x70
	private readonly IPrimitiveData<Single> _carMaxSpeed; //Field offset: 0x78
	private readonly IPrimitiveData<HelicopterDescription> _helicopter; //Field offset: 0x80
	private readonly IPrimitiveData<Single> _helicopterTargetHeight; //Field offset: 0x88
	private readonly IPrimitiveData<ClanBattleTeamDescription> _team; //Field offset: 0x90
	private readonly IPrimitiveData<Int32> _drivePatternDurationInput1; //Field offset: 0x98
	private readonly IPrimitiveData<Int32> _drivePatternDurationInput2; //Field offset: 0xA0
	private readonly IPrimitiveData<Byte> _unlockMode; //Field offset: 0xA8
	private readonly IPrimitiveData<Int32> _fireDurationStart; //Field offset: 0xB0
	private readonly IPrimitiveData<Int32> _fireDurationEnd; //Field offset: 0xB8
	private readonly IPrimitiveData<Int32> _fireDelayStart; //Field offset: 0xC0
	private readonly IPrimitiveData<Int32> _fireDelayEnd; //Field offset: 0xC8
	private readonly CustomizationData _customization; //Field offset: 0xD0
	private readonly ListData<BotMoveDirectionInputData> _botMoveDirectionInputsData; //Field offset: 0xD8
	private readonly IPrimitiveData<CopPresetDescription> _copPreset; //Field offset: 0xE0
	private readonly CarUpgradesSlotsData _carUpgradesSlots; //Field offset: 0xE8

	public List<BotMoveDirectionInput> BotMoveDirectionInputs
	{
		 get { } //Length: 336
	}

	public CarDescription Car
	{
		 get { } //Length: 70
	}

	public CargoDescription Cargo
	{
		 get { } //Length: 70
	}

	public float CarMaxSpeed
	{
		 get { } //Length: 70
	}

	public CarUpgradesInfo CarUpgradesInfo
	{
		 get { } //Length: 14
	}

	public CopPresetDescription CopPreset
	{
		 get { } //Length: 73
	}

	public CustomizationInfo CustomizationInfo
	{
		 get { } //Length: 14
	}

	public int DrivePatternDurationInput1
	{
		 get { } //Length: 73
	}

	public int DrivePatternDurationInput2
	{
		 get { } //Length: 73
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Start", "End"})]
	public ValueTuple<Int32, Int32> FireDelay
	{
		 get { } //Length: 160
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Start", "End"})]
	public ValueTuple<Int32, Int32> FireDuration
	{
		 get { } //Length: 160
	}

	public InventoryItemDescription FirstWeaponItem
	{
		 get { } //Length: 70
	}

	public WeaponSkinDescription FirstWeaponSkin
	{
		 get { } //Length: 70
	}

	public BotFlags Flags
	{
		 get { } //Length: 70
	}

	public int FTattooGrade
	{
		 get { } //Length: 85
	}

	public HelicopterDescription Helicopter
	{
		 get { } //Length: 73
	}

	public float HelicopterTargetHeight
	{
		 get { } //Length: 73
	}

	public Vector3 Position
	{
		 get { } //Length: 207
	}

	public PlayerRoleDescription Role
	{
		 get { } //Length: 181
	}

	public float RotationY
	{
		 get { } //Length: 70
	}

	public InventoryItemDescription SecondWeaponItem
	{
		 get { } //Length: 70
	}

	public WeaponSkinDescription SecondWeaponSkin
	{
		 get { } //Length: 70
	}

	public int TattooGrade
	{
		 get { } //Length: 85
	}

	public ClanBattleTeamDescription Team
	{
		 get { } //Length: 180
	}

	public InventoryItemDescription ThrowingItem
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UnlockBotMode UnlockMode
	{
		 get { } //Length: 180
	}

	public CheatSpawnBotMessage(InventoryItemDescription firstWeaponItem, WeaponSkinDescription firstWeaponSkin, InventoryItemDescription secondWeaponItem, WeaponSkinDescription secondWeaponSkin, Vector3 position, float rotationY, BotFlags flags, PlayerRoleDescription role, CargoDescription cargoDescription, CarDescription car, float carMaxSpeed, HelicopterDescription helicopter, float helicopterTargetHeight, ClanBattleTeamDescription team, InventoryItemDescription throwingItem, int drivePatternDurationInput1, int drivePatternDurationInput2, UnlockBotMode unlockMode, ValueTuple<Int32, Int32> fireDuration, ValueTuple<Int32, Int32> fireDelay, CustomizationInfo customization, int tattooGrade, int fTattooGrade, List<BotMoveDirectionInput> botMoveDirectionInputs, CopPresetDescription copPreset, CarUpgradesInfo carUpgradesInfo) { }

	public CheatSpawnBotMessage() { }

	public List<BotMoveDirectionInput> get_BotMoveDirectionInputs() { }

	public CarDescription get_Car() { }

	public CargoDescription get_Cargo() { }

	public float get_CarMaxSpeed() { }

	public CarUpgradesInfo get_CarUpgradesInfo() { }

	public CopPresetDescription get_CopPreset() { }

	public CustomizationInfo get_CustomizationInfo() { }

	public int get_DrivePatternDurationInput1() { }

	public int get_DrivePatternDurationInput2() { }

	public ValueTuple<Int32, Int32> get_FireDelay() { }

	public ValueTuple<Int32, Int32> get_FireDuration() { }

	public InventoryItemDescription get_FirstWeaponItem() { }

	public WeaponSkinDescription get_FirstWeaponSkin() { }

	public BotFlags get_Flags() { }

	public int get_FTattooGrade() { }

	public HelicopterDescription get_Helicopter() { }

	public float get_HelicopterTargetHeight() { }

	public Vector3 get_Position() { }

	public PlayerRoleDescription get_Role() { }

	public float get_RotationY() { }

	public InventoryItemDescription get_SecondWeaponItem() { }

	public WeaponSkinDescription get_SecondWeaponSkin() { }

	public int get_TattooGrade() { }

	public ClanBattleTeamDescription get_Team() { }

	public InventoryItemDescription get_ThrowingItem() { }

	public virtual string get_Type() { }

	public UnlockBotMode get_UnlockMode() { }

}

