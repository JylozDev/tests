namespace Game.Rendering.SmokeScreenEffect;

public class SmokeScreenSettings
{
	public RenderPassEvent PassEvent; //Field offset: 0x10
	public Shader SmokeScreenShader; //Field offset: 0x18
	public Color SmokeColor; //Field offset: 0x20
	[Range(0, 0.1)]
	public float SmokeDensity; //Field offset: 0x30

	public SmokeScreenSettings() { }

}

