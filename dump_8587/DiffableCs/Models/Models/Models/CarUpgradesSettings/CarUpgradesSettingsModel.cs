namespace Models.Models.CarUpgradesSettings;

public class CarUpgradesSettingsModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CarUpgradeEffectDescription, Single> <>9__13_0; //Field offset: 0x8
		public static Func<CarUpgradeEffectDescription, Single> <>9__14_0; //Field offset: 0x10
		public static Func<CarUpgradeEffectDescription, Single> <>9__15_0; //Field offset: 0x18
		public static Func<CarUpgradeEffectDescription, Single> <>9__16_0; //Field offset: 0x20
		public static Func<CarUpgradeEffectDescription, Single> <>9__17_0; //Field offset: 0x28
		public static Func<CarUpgradeEffectDescription, Single> <>9__18_0; //Field offset: 0x30
		public static Func<CarUpgradeEffectDescription, Single> <>9__19_0; //Field offset: 0x38
		public static Func<CarUpgradeEffectDescription, Single> <>9__20_0; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal float <CalculateUpgradeForBWBlockFrictionStiffness>b__20_0(CarUpgradeEffectDescription upgradeEffectDescription) { }

		internal float <CalculateUpgradeForBWLatFrictionStiffness>b__18_0(CarUpgradeEffectDescription upgradeEffectDescription) { }

		internal float <CalculateUpgradeForBWLongFrictionStiffness>b__17_0(CarUpgradeEffectDescription upgradeEffectDescription) { }

		internal float <CalculateUpgradeForDriveForceAcceleration>b__14_0(CarUpgradeEffectDescription upgradeEffectDescription) { }

		internal float <CalculateUpgradeForForwardMaxVelocity>b__13_0(CarUpgradeEffectDescription upgradeEffectDescription) { }

		internal float <CalculateUpgradeForFWBlockFrictionStiffness>b__19_0(CarUpgradeEffectDescription upgradeEffectDescription) { }

		internal float <CalculateUpgradeForFWLatFrictionStiffness>b__16_0(CarUpgradeEffectDescription upgradeEffectDescription) { }

		internal float <CalculateUpgradeForFWLongFrictionStiffness>b__15_0(CarUpgradeEffectDescription upgradeEffectDescription) { }

	}

	private readonly CarUpgradesDescription _upgradesDescription; //Field offset: 0x10
	private readonly CarUpgradesSettingsOverrideModel _overrideModel; //Field offset: 0x18

	public IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription> Ecu
	{
		 get { } //Length: 151
	}

	public IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription> EngineCooling
	{
		 get { } //Length: 151
	}

	public IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription> SteeringRack
	{
		 get { } //Length: 151
	}

	public IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription> Suspension
	{
		 get { } //Length: 151
	}

	public IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription> Turbocharger
	{
		 get { } //Length: 151
	}

	public CarUpgradesSettingsModel(CarUpgradesDescription upgradesDescription, CarUpgradesSettingsOverrideModel overrideModel) { }

	public float CalculateUpgradeForBWBlockFrictionStiffness(CarUpgradesSlotsModel upgradesSlots) { }

	public float CalculateUpgradeForBWLatFrictionStiffness(CarUpgradesSlotsModel upgradesSlots) { }

	public float CalculateUpgradeForBWLongFrictionStiffness(CarUpgradesSlotsModel upgradesSlots) { }

	public float CalculateUpgradeForDriveForceAcceleration(CarUpgradesSlotsModel upgradesSlots) { }

	public float CalculateUpgradeForForwardMaxVelocity(CarUpgradesSlotsModel upgradesSlots) { }

	public float CalculateUpgradeForFWBlockFrictionStiffness(CarUpgradesSlotsModel upgradesSlots) { }

	public float CalculateUpgradeForFWLatFrictionStiffness(CarUpgradesSlotsModel upgradesSlots) { }

	public float CalculateUpgradeForFWLongFrictionStiffness(CarUpgradesSlotsModel upgradesSlots) { }

	public IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription> get_Ecu() { }

	public IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription> get_EngineCooling() { }

	public IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription> get_SteeringRack() { }

	public IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription> get_Suspension() { }

	public IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription> get_Turbocharger() { }

	private float GetUpgradesValue(CarUpgradesSlotsModel upgradesSlots, Func<CarUpgradeEffectDescription, Single> upgradeValueFunc) { }

	private static float GetUpgradeValue(IPrimitiveModel<T> upgradeModel, IReadOnlyDictionary<T, CarUpgradeEffectDescription> upgradeEffects, Func<CarUpgradeEffectDescription, Single> upgradeValueFunc) { }

}

