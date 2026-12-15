namespace Utils.Builder.Content.Water.Scripts.Data;

public class FoamSettings
{
	public int FoamType; //Field offset: 0x10
	public AnimationCurve BasicFoam; //Field offset: 0x18
	public AnimationCurve LiteFoam; //Field offset: 0x20
	public AnimationCurve MediumFoam; //Field offset: 0x28
	public AnimationCurve DenseFoam; //Field offset: 0x30

	public FoamSettings() { }

}

