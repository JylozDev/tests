namespace Models.References.Car.Upgrades;

[BinarySerializable]
public class CarUpgradesDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<EcuCarUpgradeDescription, CarUpgradeEffectDescription>> <EcuCollection>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription>> <EngineCoolingCollection>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription>> <SteeringRackCollection>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription>> <SuspensionCollection>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription>> <TurbochargerCollection>k__BackingField; //Field offset: 0x40

	public IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription> Ecu
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<EcuCarUpgradeDescription, CarUpgradeEffectDescription>> EcuCollection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription> EngineCooling
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription>> EngineCoolingCollection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription> SteeringRack
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription>> SteeringRackCollection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription> Suspension
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription>> SuspensionCollection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription> Turbocharger
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription>> TurbochargerCollection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarUpgradesDescription(string id, int index, Lazy<IReadOnlyDictionary`2<EcuCarUpgradeDescription, CarUpgradeEffectDescription>> ecuCollection, Lazy<IReadOnlyDictionary`2<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription>> engineCoolingCollection, Lazy<IReadOnlyDictionary`2<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription>> steeringRackCollection, Lazy<IReadOnlyDictionary`2<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription>> suspensionCollection, Lazy<IReadOnlyDictionary`2<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription>> turbochargerCollection) { }

	public IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription> get_Ecu() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<EcuCarUpgradeDescription, CarUpgradeEffectDescription>> get_EcuCollection() { }

	public IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription> get_EngineCooling() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription>> get_EngineCoolingCollection() { }

	public IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription> get_SteeringRack() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription>> get_SteeringRackCollection() { }

	public IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription> get_Suspension() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription>> get_SuspensionCollection() { }

	public IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription> get_Turbocharger() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription>> get_TurbochargerCollection() { }

}

