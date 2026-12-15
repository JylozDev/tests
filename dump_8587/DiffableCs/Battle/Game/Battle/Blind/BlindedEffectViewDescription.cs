namespace Game.Battle.Blind;

public class BlindedEffectViewDescription : IIdentified
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<BlindedEffectDescription> <Identified>k__BackingField; //Field offset: 0x18
	[SerializeField]
	public Texture2D ExplosionMask; //Field offset: 0x20
	[SerializeField]
	public float ExplosionMaskStrength; //Field offset: 0x28
	[SerializeField]
	public float HardLightColorStrength; //Field offset: 0x2C
	[SerializeField]
	public float BurnColorStrength; //Field offset: 0x30
	[SerializeField]
	public float BlurStrength; //Field offset: 0x34
	[SerializeField]
	public Color FullBlindedColor; //Field offset: 0x38
	[SerializeField]
	public Color BurnColor; //Field offset: 0x48
	[SerializeField]
	public AnimationCurve BlindedOpacity; //Field offset: 0x58
	[SerializeField]
	public AnimationCurve ExplosionSize; //Field offset: 0x60
	[SerializeField]
	public AnimationCurve BackMaskOpacity; //Field offset: 0x68
	[SerializeField]
	public AnimationCurve BlindedSeveralTimesOpacity; //Field offset: 0x70
	[SerializeField]
	public bool UseChromaticAberration; //Field offset: 0x78
	[SerializeField]
	public float ChromaticAberrationStrength; //Field offset: 0x7C
	[SerializeField]
	public float ChromaticAberrationRotationSpeed; //Field offset: 0x80

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<BlindedEffectDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BlindedEffectViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<BlindedEffectDescription> get_Identified() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<BlindedEffectDescription> value) { }

}

