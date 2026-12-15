namespace Game.Global.UI.Tooltip;

[IsReadOnly]
public struct TooltipContextVehicle
{
	public readonly VehicleCharacteristicTooltipData Characteristics; //Field offset: 0x0
	public readonly float Speed; //Field offset: 0x8
	public readonly float Handling; //Field offset: 0xC
	public readonly float Acceleration; //Field offset: 0x10
	public readonly bool IsWheelDriveActive; //Field offset: 0x14
	public readonly WheelDrive WheelDrive; //Field offset: 0x18

	public TooltipContextVehicle(VehicleCharacteristicTooltipData characteristics, float speed, float handling, float acceleration, bool isWheelDriveActive, WheelDrive wheelDrive) { }

}

