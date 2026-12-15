namespace Models.References.Builder;

[BinarySerializable]
public class BuilderKinematicObjectsControllerConfig
{
	[CompilerGenerated]
	private readonly int <MainBuildingKinematicObjectsControllerCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <OutbuildingKinematicObjectsControllerCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <CompoundWallKinematicObjectsControllerCount>k__BackingField; //Field offset: 0x18

	public int CompoundWallKinematicObjectsControllerCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int KinematicObjectsControllerCount
	{
		 get { } //Length: 197
	}

	public int MainBuildingKinematicObjectsControllerCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int OutbuildingKinematicObjectsControllerCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public BuilderKinematicObjectsControllerConfig(int mainBuildingKinematicObjectsControllerCount, int outbuildingKinematicObjectsControllerCount, int compoundWallKinematicObjectsControllerCount) { }

	[CompilerGenerated]
	public int get_CompoundWallKinematicObjectsControllerCount() { }

	public int get_KinematicObjectsControllerCount() { }

	[CompilerGenerated]
	public int get_MainBuildingKinematicObjectsControllerCount() { }

	[CompilerGenerated]
	public int get_OutbuildingKinematicObjectsControllerCount() { }

}

