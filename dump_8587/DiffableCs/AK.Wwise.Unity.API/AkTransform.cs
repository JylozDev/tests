//Type is in global namespace

public class AkTransform : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public Vector3 orientationFront
	{
		 get { } //Length: 207
		 set { } //Length: 207
	}

	public Vector3 orientationTop
	{
		 get { } //Length: 207
		 set { } //Length: 207
	}

	public Vector3 position
	{
		 get { } //Length: 207
		 set { } //Length: 207
	}

	internal AkTransform(IntPtr cPtr, bool cMemoryOwn) { }

	public AkTransform() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public Vector3 get_orientationFront() { }

	public Vector3 get_orientationTop() { }

	public Vector3 get_position() { }

	internal static IntPtr getCPtr(AkTransform obj) { }

	public Vector3 OrientationFront() { }

	public Vector3 OrientationTop() { }

	public Vector3 Position() { }

	public void Set(float in_positionX, float in_positionY, float in_positionZ, float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ, float in_orientTopX, float in_orientTopY, float in_orientTopZ) { }

	public void Set(Vector3 in_position, Vector3 in_orientationFront, Vector3 in_orientationTop) { }

	public void set_orientationFront(Vector3 value) { }

	public void set_orientationTop(Vector3 value) { }

	public void set_position(Vector3 value) { }

	internal override void setCPtr(IntPtr cPtr) { }

	public void SetOrientation(Vector3 in_orientationFront, Vector3 in_orientationTop) { }

	public void SetOrientation(float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ, float in_orientTopX, float in_orientTopY, float in_orientTopZ) { }

	public void SetPosition(float in_x, float in_y, float in_z) { }

	public void SetPosition(Vector3 in_position) { }

}

