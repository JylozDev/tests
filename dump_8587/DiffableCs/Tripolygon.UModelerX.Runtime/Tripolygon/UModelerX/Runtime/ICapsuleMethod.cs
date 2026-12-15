namespace Tripolygon.UModelerX.Runtime;

public interface ICapsuleMethod
{

	public Matrix4x4 BoneMatrix
	{
		 get { } //Length: 0
	}

	public Vector3 CapsuleEnd
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Vector3 CapsuleStart
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsDisplay
	{
		 get { } //Length: 0
	}

	public float RadiusEnd
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public float RadiusInnerEnd
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public float RadiusInnerStart
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public float RadiusStart
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void CapsuleChangedCallback() { }

	public void CapsuleSelectedCallback(int selectedPoint, bool isEnter) { }

	public Matrix4x4 get_BoneMatrix() { }

	public Vector3 get_CapsuleEnd() { }

	public Vector3 get_CapsuleStart() { }

	public bool get_IsDisplay() { }

	public float get_RadiusEnd() { }

	public float get_RadiusInnerEnd() { }

	public float get_RadiusInnerStart() { }

	public float get_RadiusStart() { }

	public void set_CapsuleEnd(Vector3 value) { }

	public void set_CapsuleStart(Vector3 value) { }

	public void set_RadiusEnd(float value) { }

	public void set_RadiusInnerEnd(float value) { }

	public void set_RadiusInnerStart(float value) { }

	public void set_RadiusStart(float value) { }

}

