namespace Tripolygon.UModelerX.Runtime;

public class AvatarHumanBoneExtraData : IRiggingBoneExtraData
{
	[SerializeField]
	public int avatarHumanBoneIndex; //Field offset: 0x10
	[SerializeField]
	public Vector3 Min; //Field offset: 0x14
	[SerializeField]
	public Vector3 Max; //Field offset: 0x20
	[SerializeField]
	public Vector3 Center; //Field offset: 0x2C
	[SerializeField]
	public float AxisLength; //Field offset: 0x38
	[SerializeField]
	public bool UseDefaultValues; //Field offset: 0x3C

	public AvatarHumanBoneExtraData() { }

	internal AvatarHumanBoneExtraData Clone() { }

	internal void GetAvatarData(HumanBone humanBone) { }

}

