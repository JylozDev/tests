namespace Models.Models.CarUpgradesSlots;

public class CarUpgradesSlotsModel
{
	[CompilerGenerated]
	private readonly IData <Data>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<AlarmCarUpgradeDescription> <Alarm>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<PoliceRadioCarUpgradeDescription> <PoliceRadio>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<HornCarUpgradeDescription> <Horn>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveModel<EcuCarUpgradeDescription> <ECU>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveModel<TurbochargerCarUpgradeDescription> <Turbocharger>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveModel<EngineCoolingCarUpgradeDescription> <EngineCooling>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveModel<NitroCarUpgradeDescription> <Nitro>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveModel<SuspensionCarUpgradeDescription> <Suspension>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveModel<SteeringRackCarUpgradeDescription> <SteeringRack>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ICarTrunkInventoryUpgradeSlotsModel<TrunkInventoryCarUpgradeSlotDescription, TrunkInventoryCarUpgradeDescription> <TrunkInventorySlots>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ICarTrunkInventoryUpgradeSlotsModel<TrunkCargoInventoryCarUpgradeSlotDescription, TrunkCargoInventoryCarUpgradeDescription> <TrunkCargoInventorySlots>k__BackingField; //Field offset: 0x68

	public IPrimitiveModel<AlarmCarUpgradeDescription> Alarm
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IData Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<EcuCarUpgradeDescription> ECU
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<EngineCoolingCarUpgradeDescription> EngineCooling
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<HornCarUpgradeDescription> Horn
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsEmpty
	{
		 get { } //Length: 435
	}

	public IPrimitiveModel<NitroCarUpgradeDescription> Nitro
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<PoliceRadioCarUpgradeDescription> PoliceRadio
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<SteeringRackCarUpgradeDescription> SteeringRack
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<SuspensionCarUpgradeDescription> Suspension
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ICarTrunkInventoryUpgradeSlotsModel<TrunkCargoInventoryCarUpgradeSlotDescription, TrunkCargoInventoryCarUpgradeDescription> TrunkCargoInventorySlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ICarTrunkInventoryUpgradeSlotsModel<TrunkInventoryCarUpgradeSlotDescription, TrunkInventoryCarUpgradeDescription> TrunkInventorySlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<TurbochargerCarUpgradeDescription> Turbocharger
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarUpgradesSlotsModel(CarUpgradesSlotsData data) { }

	public void Clear() { }

	[CompilerGenerated]
	public IPrimitiveModel<AlarmCarUpgradeDescription> get_Alarm() { }

	[CompilerGenerated]
	public IData get_Data() { }

	[CompilerGenerated]
	public IPrimitiveModel<EcuCarUpgradeDescription> get_ECU() { }

	[CompilerGenerated]
	public IPrimitiveModel<EngineCoolingCarUpgradeDescription> get_EngineCooling() { }

	[CompilerGenerated]
	public IPrimitiveModel<HornCarUpgradeDescription> get_Horn() { }

	public bool get_IsEmpty() { }

	[CompilerGenerated]
	public IPrimitiveModel<NitroCarUpgradeDescription> get_Nitro() { }

	[CompilerGenerated]
	public IPrimitiveModel<PoliceRadioCarUpgradeDescription> get_PoliceRadio() { }

	[CompilerGenerated]
	public IPrimitiveModel<SteeringRackCarUpgradeDescription> get_SteeringRack() { }

	[CompilerGenerated]
	public IPrimitiveModel<SuspensionCarUpgradeDescription> get_Suspension() { }

	[CompilerGenerated]
	public ICarTrunkInventoryUpgradeSlotsModel<TrunkCargoInventoryCarUpgradeSlotDescription, TrunkCargoInventoryCarUpgradeDescription> get_TrunkCargoInventorySlots() { }

	[CompilerGenerated]
	public ICarTrunkInventoryUpgradeSlotsModel<TrunkInventoryCarUpgradeSlotDescription, TrunkInventoryCarUpgradeDescription> get_TrunkInventorySlots() { }

	[CompilerGenerated]
	public IPrimitiveModel<TurbochargerCarUpgradeDescription> get_Turbocharger() { }

	public CarUpgradeDescription GetDescriptionByType(CarUpgradeType upgradeType, int slotIndex) { }

	public void Set(CarUpgradesSlotsModel model) { }

	private void Set(AlarmCarUpgradeDescription alarm, PoliceRadioCarUpgradeDescription policeRadio, HornCarUpgradeDescription horn, EcuCarUpgradeDescription ecu, TurbochargerCarUpgradeDescription turbocharger, EngineCoolingCarUpgradeDescription engineCooling, NitroCarUpgradeDescription nitro, SuspensionCarUpgradeDescription suspension, SteeringRackCarUpgradeDescription steeringRack) { }

	public void Swap(CarUpgradesSlotsModel model) { }

}

