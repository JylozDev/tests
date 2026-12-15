namespace Tripolygon.UModelerX.Runtime;

public class AvatarData
{
	[SerializeField]
	public float upperArmTwist; //Field offset: 0x10
	[SerializeField]
	public float lowerArmTwist; //Field offset: 0x14
	[SerializeField]
	public float upperLegTwist; //Field offset: 0x18
	[SerializeField]
	public float lowerLegTwist; //Field offset: 0x1C
	[SerializeField]
	public float armStretch; //Field offset: 0x20
	[SerializeField]
	public float legStretch; //Field offset: 0x24
	[SerializeField]
	public float feetSpacing; //Field offset: 0x28
	[SerializeField]
	public bool hasTranslationDoF; //Field offset: 0x2C

	public AvatarData() { }

	public void GetAvartaData(HumanDescription humanDescription) { }

	public void SetAvartaData(ref HumanDescription humanDescription) { }

}

