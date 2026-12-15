namespace Game.Rendering.WaterEffects;

public class WaterEffectsSettings
{
	public RenderPassEvent PassEvent; //Field offset: 0x10
	public int SimulationPixelsPerMeter; //Field offset: 0x14
	public float OceanSimulationSize; //Field offset: 0x18
	public ComputeShader FeedbackShader; //Field offset: 0x20
	public float Dispersion; //Field offset: 0x28

	public WaterEffectsSettings() { }

}

