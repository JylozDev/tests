namespace Models.References.Vehicle;

public class VehicleWheelDescription
{
	[CompilerGenerated]
	private readonly bool <IsForward>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsLeft>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private readonly Vector3 <LinkLocalOffsetFromCenterOfMass>k__BackingField; //Field offset: 0x14

	public bool IsForward
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsLeft
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 LinkLocalOffsetFromCenterOfMass
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public VehicleWheelDescription(bool isForward, bool isLeft, Vector3 linkLocalOffsetFromCenterOfMass) { }

	public static IReadOnlyList<VehicleWheelDescription> CalculateWheelsFromWheelBase(in Vector3 centerOfMassToWheelBaseCenterOffsetInLocalSpace, float wheelBaseWidth, float wheelBaseLength) { }

	[CompilerGenerated]
	public bool get_IsForward() { }

	[CompilerGenerated]
	public bool get_IsLeft() { }

	[CompilerGenerated]
	public Vector3 get_LinkLocalOffsetFromCenterOfMass() { }

}

