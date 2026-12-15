namespace Models.Models.ShotInterpolation;

public class ShotInterpolationModel
{
	private Vector3 _transform; //Field offset: 0x10
	private Vector3 _lookDirection; //Field offset: 0x1C
	private Vector3 _oldTransform; //Field offset: 0x28
	[CompilerGenerated]
	private long <ShotLookOffset>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private long <ShotPositionOffset>k__BackingField; //Field offset: 0x40

	public Vector3 LookDirection
	{
		 get { } //Length: 19
	}

	public Vector3 Position
	{
		 get { } //Length: 19
	}

	public long ShotLookOffset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public long ShotPositionOffset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ShotInterpolationModel() { }

	public Vector3 get_LookDirection() { }

	public Vector3 get_Position() { }

	[CompilerGenerated]
	public long get_ShotLookOffset() { }

	[CompilerGenerated]
	public long get_ShotPositionOffset() { }

	public void Interpolate(long period, float lookDirectionX, float lookDirectionY, float lookDirectionZ, out Vector3 lerpTransform, out Vector3 lerpLookDirection) { }

	private void Lerp(float x, float y, float z, float delta, Vector3 oldValue, out Vector3 result) { }

	[CompilerGenerated]
	public void set_ShotLookOffset(long value) { }

	[CompilerGenerated]
	public void set_ShotPositionOffset(long value) { }

	public void SetLookDirection(float lookDirectionX, float lookDirectionY, float lookDirectionZ) { }

	public void SetPosition(float x, float y, float z) { }

}

