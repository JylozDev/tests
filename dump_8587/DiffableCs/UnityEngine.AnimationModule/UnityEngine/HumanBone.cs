namespace UnityEngine;

[NativeHeader("Modules/Animation/HumanDescription.h")]
[NativeType(CodegenOptions::Custom (1), "MonoHumanBone")]
[RequiredByNativeCode]
public struct HumanBone
{
	private string m_BoneName; //Field offset: 0x0
	private string m_HumanName; //Field offset: 0x8
	[NativeName("m_Limit")]
	public HumanLimit limit; //Field offset: 0x10

	public string boneName
	{
		 get { } //Length: 6
		 set { } //Length: 8
	}

	public string humanName
	{
		 get { } //Length: 7
		 set { } //Length: 13
	}

	public string get_boneName() { }

	public string get_humanName() { }

	public void set_boneName(string value) { }

	public void set_humanName(string value) { }

}

