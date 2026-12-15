namespace UnityEngine;

[NativeHeader("Modules/Animation/ScriptBindings/AvatarBuilder.bindings.h")]
[NativeHeader("Modules/Animation/HumanDescription.h")]
public struct HumanDescription
{
	[NativeName("m_Human")]
	public HumanBone[] human; //Field offset: 0x0
	[NativeName("m_Skeleton")]
	public SkeletonBone[] skeleton; //Field offset: 0x8
	internal float m_ArmTwist; //Field offset: 0x10
	internal float m_ForeArmTwist; //Field offset: 0x14
	internal float m_UpperLegTwist; //Field offset: 0x18
	internal float m_LegTwist; //Field offset: 0x1C
	internal float m_ArmStretch; //Field offset: 0x20
	internal float m_LegStretch; //Field offset: 0x24
	internal float m_FeetSpacing; //Field offset: 0x28
	internal float m_GlobalScale; //Field offset: 0x2C
	internal string m_RootMotionBoneName; //Field offset: 0x30
	internal bool m_HasTranslationDoF; //Field offset: 0x38
	internal bool m_HasExtraRoot; //Field offset: 0x39
	internal bool m_SkeletonHasParents; //Field offset: 0x3A

	public float armStretch
	{
		 get { } //Length: 8
		 set { } //Length: 6
	}

	public float feetSpacing
	{
		 get { } //Length: 8
		 set { } //Length: 6
	}

	public bool hasTranslationDoF
	{
		 get { } //Length: 7
		 set { } //Length: 4
	}

	public float legStretch
	{
		 get { } //Length: 8
		 set { } //Length: 6
	}

	public float lowerArmTwist
	{
		 get { } //Length: 8
		 set { } //Length: 6
	}

	public float lowerLegTwist
	{
		 get { } //Length: 8
		 set { } //Length: 6
	}

	public float upperArmTwist
	{
		 get { } //Length: 8
		 set { } //Length: 6
	}

	public float upperLegTwist
	{
		 get { } //Length: 8
		 set { } //Length: 6
	}

	public float get_armStretch() { }

	public float get_feetSpacing() { }

	public bool get_hasTranslationDoF() { }

	public float get_legStretch() { }

	public float get_lowerArmTwist() { }

	public float get_lowerLegTwist() { }

	public float get_upperArmTwist() { }

	public float get_upperLegTwist() { }

	public void set_armStretch(float value) { }

	public void set_feetSpacing(float value) { }

	public void set_hasTranslationDoF(bool value) { }

	public void set_legStretch(float value) { }

	public void set_lowerArmTwist(float value) { }

	public void set_lowerLegTwist(float value) { }

	public void set_upperArmTwist(float value) { }

	public void set_upperLegTwist(float value) { }

}

