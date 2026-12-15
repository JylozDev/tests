namespace Tripolygon.UModelerX.Runtime;

public class WeightMirrorCommand : RiggingCommand
{
	[SerializeField]
	private BoneWeight[] backupBoneWeights; //Field offset: 0x60
	[SerializeField]
	private RiggingData transRiggingData; //Field offset: 0x68
	[SerializeField]
	private BoneWeight[] transBoneWeights; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private PlaneEx <MirrorPlane>k__BackingField; //Field offset: 0x78

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public PlaneEx MirrorPlane
	{
		[CompilerGenerated]
		 get { } //Length: 142
		[CompilerGenerated]
		 set { } //Length: 139
	}

	public WeightMirrorCommand() { }

	public WeightMirrorCommand(PlaneEx inMirrorPlane) { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public PlaneEx get_MirrorPlane() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	public virtual void RestoreData() { }

	[CompilerGenerated]
	public void set_MirrorPlane(PlaneEx value) { }

}

