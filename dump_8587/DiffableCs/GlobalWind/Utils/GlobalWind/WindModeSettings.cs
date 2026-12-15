namespace Utils.GlobalWind;

public class WindModeSettings
{
	[Range(1, 20)]
	public int ChangeWindDirectionTimes; //Field offset: 0x10
	[Range(1, 20)]
	public int ChangeSpeedForEachWindDirectionTimes; //Field offset: 0x14
	[Range(1, 10)]
	public int WindChangeSpeedWhenChangingDirectionDuration; //Field offset: 0x18
	[Range(1, 10)]
	public int WindChangeSpeedDuration; //Field offset: 0x1C
	[Range(1, 5)]
	public int WindZeroingDuration; //Field offset: 0x20
	[Range(0, 1)]
	public float MinTargetWindStrength; //Field offset: 0x24
	[Range(0, 1)]
	public float MaxTargetWindStrength; //Field offset: 0x28

	public WindModeSettings() { }

}

