namespace Models.Utils.Extensions.Vehicles;

public static class VehicleSettingsOverrideExtensions
{

	public static List<CarTransmissionGearDescription> DeserializeCarTransmissionGears(Byte[] rawData) { }

	public static Dictionary<T, CarUpgradeEffectDescription> DeserializeCarUpgrades(Byte[] rawData, ItemReadDelegate<T> readKeyFunc) { }

	public static Curve DeserializeCurve(Byte[] rawData) { }

	public static Byte[] SerializeCarTransmissionGears(List<CarTransmissionGearDescription> data) { }

	public static Byte[] SerializeCarUpgrades(Dictionary<T, CarUpgradeEffectDescription> data, ItemWriteDelegate<T> writeKeyFunc) { }

	public static Byte[] SerializeCurve(Curve data) { }

}

