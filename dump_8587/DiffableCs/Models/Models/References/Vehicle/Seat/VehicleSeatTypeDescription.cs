namespace Models.References.Vehicle.Seat;

public class VehicleSeatTypeDescription : EnumItem
{
	private static readonly Enum<VehicleSeatTypeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly VehicleSeatTypeDescription <DefaultCar>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly VehicleSeatTypeDescription <DefaultHelicopter>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly VehicleSeatTypeDescription <SportCar>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BattleCharacterAnimatorStateDescription <DriverCharacterAnimatorState>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BattleCharacterAnimatorStateDescription <DriverStartingEngineCharacterAnimatorState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BattleCharacterAnimatorStateDescription <PassengerCharacterAnimatorState>k__BackingField; //Field offset: 0x30

	public static VehicleSeatTypeDescription DefaultCar
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VehicleSeatTypeDescription DefaultHelicopter
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public BattleCharacterAnimatorStateDescription DriverCharacterAnimatorState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterAnimatorStateDescription DriverStartingEngineCharacterAnimatorState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static ReadOnlyEnum<VehicleSeatTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	public BattleCharacterAnimatorStateDescription PassengerCharacterAnimatorState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static VehicleSeatTypeDescription SportCar
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static VehicleSeatTypeDescription() { }

	private VehicleSeatTypeDescription(string id, BattleCharacterAnimatorStateDescription driverCharacterAnimatorState, BattleCharacterAnimatorStateDescription passengerCharacterAnimatorState, BattleCharacterAnimatorStateDescription driverStartingEngineCharacterAnimatorState) { }

	[CompilerGenerated]
	public static VehicleSeatTypeDescription get_DefaultCar() { }

	[CompilerGenerated]
	public static VehicleSeatTypeDescription get_DefaultHelicopter() { }

	[CompilerGenerated]
	public BattleCharacterAnimatorStateDescription get_DriverCharacterAnimatorState() { }

	[CompilerGenerated]
	public BattleCharacterAnimatorStateDescription get_DriverStartingEngineCharacterAnimatorState() { }

	public static ReadOnlyEnum<VehicleSeatTypeDescription> get_Enum() { }

	[CompilerGenerated]
	public BattleCharacterAnimatorStateDescription get_PassengerCharacterAnimatorState() { }

	[CompilerGenerated]
	public static VehicleSeatTypeDescription get_SportCar() { }

}

