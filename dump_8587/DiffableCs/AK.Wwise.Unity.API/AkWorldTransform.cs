//Type is in global namespace

public class AkWorldTransform : IDisposable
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

	public AkVector64 position
	{
		 get { } //Length: 283
		 set { } //Length: 204
	}

	internal AkWorldTransform(IntPtr cPtr, bool cMemoryOwn) { }

	public AkWorldTransform() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public Vector3 get_orientationFront() { }

	public Vector3 get_orientationTop() { }

	public AkVector64 get_position() { }

	internal static IntPtr getCPtr(AkWorldTransform obj) { }

	public Vector3 OrientationFront() { }

	public Vector3 OrientationTop() { }

	public AkVector64 Position() { }

	public void Set(double in_positionX, double in_positionY, double in_positionZ, float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ, float in_orientTopX, float in_orientTopY, float in_orientTopZ) { }

	public void Set(AkVector64 in_position, Vector3 in_orientationFront, Vector3 in_orientationTop) { }

	public void set_orientationFront(Vector3 value) { }

	public void set_orientationTop(Vector3 value) { }

	public void set_position(AkVector64 value) { }

	internal override void setCPtr(IntPtr cPtr) { }

	public void SetOrientation(Vector3 in_orientationFront, Vector3 in_orientationTop) { }

	public void SetOrientation(float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ, float in_orientTopX, float in_orientTopY, float in_orientTopZ) { }

	public void SetPosition(double in_x, double in_y, double in_z) { }

	public void SetPosition(AkVector64 in_position) { }

}

