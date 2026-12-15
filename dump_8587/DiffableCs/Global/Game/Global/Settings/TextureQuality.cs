namespace Game.Global.Settings;

[IsReadOnly]
public struct TextureQuality : IEquatable<TextureQuality>
{
	public readonly int GlobalTextureMipmapLimit; //Field offset: 0x0
	public readonly int StreamingMipmapsMemoryBudget; //Field offset: 0x4
	public readonly AnisotropicFiltering AnisotropicFiltering; //Field offset: 0x8

	public TextureQuality(int globalTextureMipmapLimit, int streamingMipmapsMemoryBudget, AnisotropicFiltering anisotropicFiltering) { }

	public void Apply() { }

	public override bool Equals(TextureQuality other) { }

	public virtual bool Equals(object obj) { }

	public static TextureQuality From(GraphicsSettingsPreset preset) { }

	public virtual int GetHashCode() { }

}

