namespace Tripolygon.UModelerX.Runtime;

public class RiggingBoneRemapCommand : UMXModelerCommandBase
{
	public List<Int32> weightIndexChanged; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Transform <ModelTransform>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Transform <RootBone>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private BoneWeight[] <BackupBoneWeights>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private RiggingData <newRiggingData>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private RiggingDataBackup <backupRiggingData>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <BindBoneIndexModify>k__BackingField; //Field offset: 0x88

	public BoneWeight[] BackupBoneWeights
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RiggingDataBackup backupRiggingData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Int32[] BindBoneIndexModify
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public Transform ModelTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RiggingData newRiggingData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Transform RootBone
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RiggingBoneRemapCommand(UModelerXEditableMesh inModeler, Transform rootBone) { }

	public virtual void BackupData() { }

	[CompilerGenerated]
	public BoneWeight[] get_BackupBoneWeights() { }

	[CompilerGenerated]
	public RiggingDataBackup get_backupRiggingData() { }

	[CompilerGenerated]
	public Int32[] get_BindBoneIndexModify() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Transform get_ModelTransform() { }

	[CompilerGenerated]
	public RiggingData get_newRiggingData() { }

	[CompilerGenerated]
	public Transform get_RootBone() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public virtual void RestoreData() { }

	[CompilerGenerated]
	public void set_BackupBoneWeights(BoneWeight[] value) { }

	[CompilerGenerated]
	public void set_backupRiggingData(RiggingDataBackup value) { }

	[CompilerGenerated]
	public void set_BindBoneIndexModify(Int32[] value) { }

	[CompilerGenerated]
	public void set_ModelTransform(Transform value) { }

	[CompilerGenerated]
	public void set_newRiggingData(RiggingData value) { }

	[CompilerGenerated]
	public void set_RootBone(Transform value) { }

}

