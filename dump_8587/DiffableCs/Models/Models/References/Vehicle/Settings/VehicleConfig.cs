namespace Models.References.Vehicle.Settings;

[BinarySerializable]
public class VehicleConfig
{
	[CompilerGenerated]
	private readonly int <MaxWheelsCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <LeaveDuration>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <DelayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <SuspensionPredictionLength>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <UnderWaterStateHysteresis>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <UnderWaterLinearDrag>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <UnderWaterAngularDrag>k__BackingField; //Field offset: 0x34

	public long DelayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long LeaveDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxWheelsCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public float SuspensionPredictionLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float UnderWaterAngularDrag
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float UnderWaterLinearDrag
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float UnderWaterStateHysteresis
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public VehicleConfig(int maxWheelsCount, long leaveDuration, long delayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem, float suspensionPredictionLength, float underWaterStateHysteresis, float underWaterLinearDrag, float underWaterAngularDrag) { }

	[CompilerGenerated]
	public long get_DelayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem() { }

	[CompilerGenerated]
	public long get_LeaveDuration() { }

	[CompilerGenerated]
	public int get_MaxWheelsCount() { }

	[CompilerGenerated]
	public float get_SuspensionPredictionLength() { }

	[CompilerGenerated]
	public float get_UnderWaterAngularDrag() { }

	[CompilerGenerated]
	public float get_UnderWaterLinearDrag() { }

	[CompilerGenerated]
	public float get_UnderWaterStateHysteresis() { }

}

