namespace Utils.Builder.Content.Water.Scripts.FFT.RendererFeature;

public class WaterFFTRendererFeature : ScriptableRendererFeature
{
	private WaterFFTPass _waterFFTPass; //Field offset: 0x20

	public WaterFFTRendererFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	public void DisposeWaterFFTPass() { }

	public void InitializeWaterFFT(WaterFFTModuleSettings settings) { }

}

