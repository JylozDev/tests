namespace Models.Models.CarUpgradesSettingsOverride;

public class CarUpgradesSettingsOverrideModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemReadDelegate<EcuCarUpgradeDescription> <>9__21_0; //Field offset: 0x8
		public static ItemReadDelegate<EngineCoolingCarUpgradeDescription> <>9__21_1; //Field offset: 0x10
		public static ItemReadDelegate<SteeringRackCarUpgradeDescription> <>9__21_2; //Field offset: 0x18
		public static ItemReadDelegate<SuspensionCarUpgradeDescription> <>9__21_3; //Field offset: 0x20
		public static ItemReadDelegate<TurbochargerCarUpgradeDescription> <>9__21_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <AlignLocalVersionWithDataVersion>b__21_0(IBinaryReadStream stream, out EcuCarUpgradeDescription item) { }

		internal bool <AlignLocalVersionWithDataVersion>b__21_1(IBinaryReadStream stream, out EngineCoolingCarUpgradeDescription item) { }

		internal bool <AlignLocalVersionWithDataVersion>b__21_2(IBinaryReadStream stream, out SteeringRackCarUpgradeDescription item) { }

		internal bool <AlignLocalVersionWithDataVersion>b__21_3(IBinaryReadStream stream, out SuspensionCarUpgradeDescription item) { }

		internal bool <AlignLocalVersionWithDataVersion>b__21_4(IBinaryReadStream stream, out TurbochargerCarUpgradeDescription item) { }

	}

	private readonly CarUpgradesSettingsOverrideData _data; //Field offset: 0x10
	private int _dataVersion; //Field offset: 0x18
	private Dictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription> _ecu; //Field offset: 0x20
	private Dictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription> _engineCooling; //Field offset: 0x28
	private Dictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription> _steeringRack; //Field offset: 0x30
	private Dictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription> _suspension; //Field offset: 0x38
	private Dictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription> _turbocharger; //Field offset: 0x40

	public IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription> Ecu
	{
		 get { } //Length: 26
	}

	public IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription> EngineCooling
	{
		 get { } //Length: 26
	}

	public bool OverrideEnabled
	{
		 get { } //Length: 85
	}

	public IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription> SteeringRack
	{
		 get { } //Length: 26
	}

	public IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription> Suspension
	{
		 get { } //Length: 26
	}

	public IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription> Turbocharger
	{
		 get { } //Length: 26
	}

	public CarUpgradesSettingsOverrideModel(CarUpgradesSettingsOverrideData data) { }

	private void AlignLocalVersionWithDataVersion() { }

	public IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription> get_Ecu() { }

	public IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription> get_EngineCooling() { }

	public bool get_OverrideEnabled() { }

	public IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription> get_SteeringRack() { }

	public IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription> get_Suspension() { }

	public IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription> get_Turbocharger() { }

	public void SetOverrideData(Byte[] ecu, Byte[] engineCooling, Byte[] steeringRack, Byte[] suspension, Byte[] turbocharger) { }

}

