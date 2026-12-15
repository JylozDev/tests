namespace Game.Battle.Car;

[CreateAssetMenu(fileName = "CarEngineViewDescription", menuName = "ScriptableObjects/ViewDescription/CarEngineViewDescription")]
public class CarEngineViewDescription : ViewDescriptions<EcuCarUpgradeDescription, CarEngineConfigWithECOViewDescription>
{
	[SerializeField]
	private CarEngineConfigViewDescription _default; //Field offset: 0x28

	public CarEngineViewDescription() { }

	protected virtual void AfterDeserialize() { }

	public CarEngineConfigViewDescription GetEngineConfig(EcuCarUpgradeDescription ecu) { }

}

