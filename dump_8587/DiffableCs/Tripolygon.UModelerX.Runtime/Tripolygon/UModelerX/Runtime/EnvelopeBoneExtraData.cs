namespace Tripolygon.UModelerX.Runtime;

public class EnvelopeBoneExtraData : IRiggingBoneExtraData
{
	[SerializeField]
	public bool IsEnable; //Field offset: 0x10
	[SerializeField]
	public Vector3 startPosition; //Field offset: 0x14
	[SerializeField]
	public Vector3 endPosition; //Field offset: 0x20
	[SerializeField]
	public float startRadius; //Field offset: 0x2C
	[SerializeField]
	public float endRadius; //Field offset: 0x30
	[SerializeField]
	public float startInnerRadius; //Field offset: 0x34
	[SerializeField]
	public float endInnerRadius; //Field offset: 0x38

	public float EndInnerRadius
	{
		 get { } //Length: 6
		 set { } //Length: 17
	}

	public float EndRadius
	{
		 get { } //Length: 6
		 set { } //Length: 21
	}

	public float StartInnerRadius
	{
		 get { } //Length: 6
		 set { } //Length: 17
	}

	public float StartRadius
	{
		 get { } //Length: 6
		 set { } //Length: 21
	}

	public EnvelopeBoneExtraData() { }

	internal EnvelopeBoneExtraData Clone() { }

	public float get_EndInnerRadius() { }

	public float get_EndRadius() { }

	public float get_StartInnerRadius() { }

	public float get_StartRadius() { }

	public void Init(List<RiggingBone> riggingBones, RiggingBone riggingBone) { }

	public void set_EndInnerRadius(float value) { }

	public void set_EndRadius(float value) { }

	public void set_StartInnerRadius(float value) { }

	public void set_StartRadius(float value) { }

}

