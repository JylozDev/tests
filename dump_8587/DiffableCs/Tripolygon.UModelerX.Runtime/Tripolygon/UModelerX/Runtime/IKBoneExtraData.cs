namespace Tripolygon.UModelerX.Runtime;

public class IKBoneExtraData : IRiggingBoneExtraData
{
	[SerializeField]
	public bool isIKTarget; //Field offset: 0x10
	public Vector3 polePosition; //Field offset: 0x14

	public bool IsIKTarget
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public Vector3 PolePosition
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public IKBoneExtraData() { }

	internal IKBoneExtraData Clone() { }

	public bool get_IsIKTarget() { }

	public Vector3 get_PolePosition() { }

	public void Init(List<RiggingBone> riggingBones, RiggingBone riggingBone) { }

	public void set_IsIKTarget(bool value) { }

	public void set_PolePosition(Vector3 value) { }

}

