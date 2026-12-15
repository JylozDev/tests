namespace Tripolygon.UModelerX.Runtime;

public class AutoWeightBoneExtraData : IRiggingBoneExtraData
{
	[SerializeField]
	public bool isExclude; //Field offset: 0x10

	public bool IsExclude
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public AutoWeightBoneExtraData() { }

	internal AutoWeightBoneExtraData Clone() { }

	public bool get_IsExclude() { }

	public void Init() { }

	public void set_IsExclude(bool value) { }

}

