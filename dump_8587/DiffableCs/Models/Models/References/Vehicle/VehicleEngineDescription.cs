namespace Models.References.Vehicle;

[BinarySerializable]
public class VehicleEngineDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <StartDuration>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <StopDuration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <MinNormalizedSpeedForHandling>k__BackingField; //Field offset: 0x30

	public float MinNormalizedSpeedForHandling
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long StartDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long StopDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleEngineDescription(string id, int index, long startDuration, long stopDuration, float minNormalizedSpeedForHandling) { }

	[CompilerGenerated]
	public float get_MinNormalizedSpeedForHandling() { }

	[CompilerGenerated]
	public long get_StartDuration() { }

	[CompilerGenerated]
	public long get_StopDuration() { }

}

