namespace Models.References.Vehicle.Seat;

[BinarySerializable]
public class VehicleSeatDescription
{
	[CompilerGenerated]
	private readonly int <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <LocalPosition>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Vector3 <LocalExitPosition>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsDriver>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly bool <CanChangeRadio>k__BackingField; //Field offset: 0x2D

	public bool CanChangeRadio
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsDriver
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 LocalExitPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 LocalPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public int Type
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public VehicleSeatDescription(int type, in Vector3 localPosition, in Vector3 localExitPosition) { }

	[CompilerGenerated]
	public bool get_CanChangeRadio() { }

	[CompilerGenerated]
	public bool get_IsDriver() { }

	[CompilerGenerated]
	public Vector3 get_LocalExitPosition() { }

	[CompilerGenerated]
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	public int get_Type() { }

	private bool IsFlagSet(int flag) { }

}

