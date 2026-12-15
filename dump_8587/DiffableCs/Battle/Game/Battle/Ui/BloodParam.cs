namespace Game.Battle.Ui;

public class BloodParam
{
	[Range(0, 1)]
	public float hp; //Field offset: 0x10
	[Range(0, 1)]
	public float alpha1; //Field offset: 0x14
	[Range(0, 1)]
	public float alpha2; //Field offset: 0x18
	public float fadeSpeed; //Field offset: 0x1C

	public BloodParam() { }

}

