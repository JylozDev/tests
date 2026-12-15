namespace Game.Rendering.BlindedEffect;

public class BlindingSettings
{
	[Header("Settings")]
	[Space]
	public RenderPassEvent Pass; //Field offset: 0x10
	public Shader BlindingShader; //Field offset: 0x18
	public Compression EffectCompression; //Field offset: 0x20

	public BlindingSettings() { }

}

