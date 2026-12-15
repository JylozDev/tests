namespace Game.Battle.Cheats.CarSettings;

public struct CarSettingsCheatUpgradesItem
{
	[HideInInspector]
	public string Id; //Field offset: 0x0
	public float ForwardMaxVelocity; //Field offset: 0x8
	public float DriveForceAcceleration; //Field offset: 0xC
	public float FwLongFrictionStiffness; //Field offset: 0x10
	public float FwLatFrictionStiffness; //Field offset: 0x14
	public float BwLongFrictionStiffness; //Field offset: 0x18
	public float BwLatFrictionStiffness; //Field offset: 0x1C
	public float FwBlockFrictionStiffness; //Field offset: 0x20
	public float BwBlockFrictionStiffness; //Field offset: 0x24

}

