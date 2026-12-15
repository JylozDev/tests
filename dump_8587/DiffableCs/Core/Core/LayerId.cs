namespace Core;

public static class LayerId
{
	public static readonly int Default; //Field offset: 0x0
	public static readonly int Target; //Field offset: 0x4
	public static readonly int TargetObstacle; //Field offset: 0x8
	public static readonly int Player; //Field offset: 0xC
	public static readonly int Npc; //Field offset: 0x10
	public static readonly int Customize; //Field offset: 0x14
	public static readonly int MainMenu; //Field offset: 0x18
	public static readonly int Glass; //Field offset: 0x1C
	public static readonly int Bush; //Field offset: 0x20
	public static readonly int Smoke; //Field offset: 0x24
	public static readonly int BuildingInterior; //Field offset: 0x28
	public static readonly int SSRDoubleRenderer; //Field offset: 0x2C
	public static readonly int LODTextureBaked; //Field offset: 0x30
	public static readonly int Water; //Field offset: 0x34
	public static readonly int WaterDepth; //Field offset: 0x38
	public static readonly int Terrain; //Field offset: 0x3C
	public static readonly int TerrainBuilderDefaultLayer; //Field offset: 0x40
	public static readonly int TerrainBuilderCameraRenderLayer; //Field offset: 0x44
	public static readonly int Dynamic; //Field offset: 0x48
	public static readonly int Decals; //Field offset: 0x4C
	public static readonly int Roulette; //Field offset: 0x50
	public static readonly int WaterDynamicEffects; //Field offset: 0x54

	private static LayerId() { }

	public static int ToMask(int layer) { }

}

