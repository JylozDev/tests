namespace Game.Global.Inventory.Reveal.Views;

public struct RevealShineFxSettings
{
	internal enum BlendMode : int
	{
		AlphaBlend = 0,
		Additive = 1,
	}

	public Sprite ShineSprite; //Field offset: 0x0
	public BlendMode Blend; //Field offset: 0x8
	public PaletteColor Color; //Field offset: 0x10
	public float Angle; //Field offset: 0x18
	[Range(0.001, 2)]
	public float Width; //Field offset: 0x1C
	[Range(0.001, 1)]
	public float Softness; //Field offset: 0x20
	[Range(0, 5)]
	public float Intensity; //Field offset: 0x24
	[Min(0)]
	public float Duration; //Field offset: 0x28
	public AnimationCurve ProgressCurve; //Field offset: 0x30

}

