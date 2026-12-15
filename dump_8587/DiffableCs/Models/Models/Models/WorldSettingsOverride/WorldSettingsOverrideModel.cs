namespace Models.Models.WorldSettingsOverride;

public class WorldSettingsOverrideModel
{
	private readonly Dictionary<CarDescription, CarSettingsOverrideModel> _cars; //Field offset: 0x10
	private readonly Dictionary<HelicopterDescription, HelicopterSettingsOverrideModel> _helicopters; //Field offset: 0x18

	public WorldSettingsOverrideModel(WorldSettingsOverrideData data) { }

	public CarSettingsOverrideModel GetCar(CarDescription description) { }

	public HelicopterSettingsOverrideModel GetHelicopter(HelicopterDescription description) { }

}

