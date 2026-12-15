namespace Game.Rendering.BlindedEffect;

public struct BlindingPropertiesRuntime
{
	public Texture2D ExplosionMask; //Field offset: 0x0
	public float ExplosionMaskStrength; //Field offset: 0x8
	public float HardLightColorStrength; //Field offset: 0xC
	public float BurnColorStrength; //Field offset: 0x10
	public float BlurStrength; //Field offset: 0x14
	public Color FullBlindedColor; //Field offset: 0x18
	public Color BurnColor; //Field offset: 0x28
	public float BlindedOpacity; //Field offset: 0x38
	public float ExplosionSize; //Field offset: 0x3C
	public float BackFrontMask; //Field offset: 0x40
	public bool UseChromaticAberration; //Field offset: 0x44
	public float ChromaticAberrationStrength; //Field offset: 0x48
	public float ChromaticAberrationRotationSpeed; //Field offset: 0x4C
	public bool IsBlindedSeveralTimes; //Field offset: 0x50
	public float BlindedSeveralTimesOpacity; //Field offset: 0x54
	public Vector2 FlashGrenadeExplosionNormalizedScreenUv; //Field offset: 0x58

}

