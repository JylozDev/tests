namespace Tripolygon.UModelerX.Runtime;

public class ResetEnvelopeCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private int <BoneIndex>k__BackingField; //Field offset: 0x58
	[SerializeField]
	private EnvelopeBoneExtraData backupEnvelopeData; //Field offset: 0x60

	public EnvelopeBoneExtraData BackupEnvelopeData
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int BoneIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ResetEnvelopeCommand(UModelerXEditableMesh modelerMesh, int inBoneIndex) { }

	public virtual void BackupData() { }

	public EnvelopeBoneExtraData get_BackupEnvelopeData() { }

	[CompilerGenerated]
	public int get_BoneIndex() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public virtual void RestoreData() { }

	public void set_BackupEnvelopeData(EnvelopeBoneExtraData value) { }

	[CompilerGenerated]
	public void set_BoneIndex(int value) { }

}

