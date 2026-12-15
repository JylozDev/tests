namespace UnityEngine;

[NativeHeader("Modules/Animation/ScriptBindings/AvatarBuilder.bindings.h")]
[NativeHeader("Modules/Animation/HumanDescription.h")]
[NativeType(CodegenOptions::Custom (1), "MonoHumanLimit")]
public struct HumanLimit
{
	private Vector3 m_Min; //Field offset: 0x0
	private Vector3 m_Max; //Field offset: 0xC
	private Vector3 m_Center; //Field offset: 0x18
	private float m_AxisLength; //Field offset: 0x24
	private int m_UseDefaultValues; //Field offset: 0x28

	public float axisLength
	{
		 get { } //Length: 8
		 set { } //Length: 6
	}

	public Vector3 center
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 max
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 min
	{
		 get { } //Length: 18
		 set { } //Length: 9314
	}

	public bool useDefaultValues
	{
		 get { } //Length: 10
		 set { } //Length: 9
	}

	public float get_axisLength() { }

	public Vector3 get_center() { }

	public Vector3 get_max() { }

	public Vector3 get_min() { }

	public bool get_useDefaultValues() { }

	public void set_axisLength(float value) { }

	public void set_center(Vector3 value) { }

	public void set_max(Vector3 value) { }

	public void set_min(Vector3 value) { }

	public void set_useDefaultValues(bool value) { }

}

