namespace Game.Rendering.WaterEffects;

public static class WaterEffectsShaderConstants
{
	public const string ClearSimulationKernel = "ClearSimulation"; //Field offset: 0x0
	public const string RunSimulationKernel = "RunSimulation"; //Field offset: 0x0
	public const string CalculateNormalsKernel = "CalculateNormals"; //Field offset: 0x0
	public static readonly int StateToClear; //Field offset: 0x0
	public static readonly int Dispersion; //Field offset: 0x4
	public static readonly int EmitOneShotEmitters; //Field offset: 0x8
	public static readonly int PreviousState; //Field offset: 0xC
	public static readonly int CurrentState; //Field offset: 0x10
	public static readonly int ResultState; //Field offset: 0x14
	public static readonly int SimulationOffsetWS; //Field offset: 0x18
	public static readonly int SimulationScaleWS; //Field offset: 0x1C
	public static readonly int PreviousStateOffsetWS; //Field offset: 0x20
	public static readonly int CurrentStateOffsetWS; //Field offset: 0x24
	public static readonly int NormalHeight; //Field offset: 0x28
	public static readonly int ResultNormal; //Field offset: 0x2C
	public static readonly int SimulationResolution; //Field offset: 0x30
	public static readonly int WaterSurfacePositionWSY; //Field offset: 0x34
	public static readonly int SimulatedWater; //Field offset: 0x38
	public static readonly int SimulatedWaterNormal; //Field offset: 0x3C
	public static readonly int SimulatedWaterOffsetWS; //Field offset: 0x40
	public static readonly int SimulatedWaterScaleWS; //Field offset: 0x44
	public static readonly GlobalKeyword SimulatedWaterEnabled; //Field offset: 0x48
	public static readonly int SimulatedWaterIsOcean; //Field offset: 0x4C

	private static WaterEffectsShaderConstants() { }

}

