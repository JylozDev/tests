namespace Game.Battle.Car;

public class CarEngineConfigWithECOViewDescription : CarEngineConfigViewDescription, IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<EcuCarUpgradeDescription> <Identified>k__BackingField; //Field offset: 0x48

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<EcuCarUpgradeDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CarEngineConfigWithECOViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<EcuCarUpgradeDescription> get_Identified() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<EcuCarUpgradeDescription> value) { }

}

