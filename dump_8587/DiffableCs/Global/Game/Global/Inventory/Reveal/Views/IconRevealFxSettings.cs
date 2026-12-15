namespace Game.Global.Inventory.Reveal.Views;

public struct IconRevealFxSettings
{
	public PaletteColor RevealColor; //Field offset: 0x0
	public PaletteColor GlowColor; //Field offset: 0x8
	[Range(0, 10)]
	public float GlowIntensity; //Field offset: 0x10
	[Range(0.05, 8)]
	public float GlowPower; //Field offset: 0x14
	[Min(0)]
	public float Duration; //Field offset: 0x18
	public AnimationCurve ProgressCurve; //Field offset: 0x20

}

