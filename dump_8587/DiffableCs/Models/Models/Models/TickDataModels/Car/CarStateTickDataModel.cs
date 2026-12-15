namespace Models.Models.TickDataModels.Car;

public class CarStateTickDataModel
{
	public bool IsStuckInSurface; //Field offset: 0x10
	public bool IsAvailableToFlip; //Field offset: 0x11
	public long ParkingOverTs; //Field offset: 0x18
	public float LinearVelocityAlongZRatioWithUpgrades; //Field offset: 0x20
	public float LinearVelocityAlongZRatioWithoutUpgrades; //Field offset: 0x24
	public float SignedLinearVelocityAlongZRatioWithUpgrades; //Field offset: 0x28
	public float SignedLinearVelocityAlongZRatioWithoutUpgrades; //Field offset: 0x2C
	public float LinearVelocityAtBackwardAxleMagnitude; //Field offset: 0x30
	public float LinearVelocityAtBackwardAxleAlongBasisX; //Field offset: 0x34
	public bool IsDriftingToLeft; //Field offset: 0x38
	public bool IsDriftingToRight; //Field offset: 0x39

	public CarStateTickDataModel() { }

}

