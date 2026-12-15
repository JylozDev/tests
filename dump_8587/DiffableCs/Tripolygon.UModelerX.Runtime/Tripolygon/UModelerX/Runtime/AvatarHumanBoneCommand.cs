namespace Tripolygon.UModelerX.Runtime;

public class AvatarHumanBoneCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private int <BoneIndex>k__BackingField; //Field offset: 0x58
	[SerializeField]
	public int avatarHumanBoneIndex; //Field offset: 0x5C
	[SerializeField]
	public Vector3 Min; //Field offset: 0x60
	[SerializeField]
	public Vector3 Max; //Field offset: 0x6C
	[SerializeField]
	public Vector3 Center; //Field offset: 0x78
	[SerializeField]
	public float AxisLength; //Field offset: 0x84
	[SerializeField]
	public bool UseDefaultValues; //Field offset: 0x88
	[SerializeField]
	private AvatarHumanBoneExtraData backupEnvelopeData; //Field offset: 0x90
	[SerializeField]
	private bool isBackupEnvelopeData; //Field offset: 0x98

	public AvatarHumanBoneExtraData BackupAvatarHumanBoneData
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public int BoneIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AvatarHumanBoneCommand() { }

	public AvatarHumanBoneCommand(UModelerXEditableMesh modelerMesh, int inBoneIndex, int avatarHumanBoneIndex) { }

	[CompilerGenerated]
	private bool <CheckHumanBoneIndex>b__0_0(AvatarHumanBoneExtraData a) { }

	public virtual void BackupData() { }

	public bool CheckHumanBoneIndex() { }

	public AvatarHumanBoneExtraData get_BackupAvatarHumanBoneData() { }

	[CompilerGenerated]
	public int get_BoneIndex() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public virtual void RestoreData() { }

	public void set_BackupAvatarHumanBoneData(AvatarHumanBoneExtraData value) { }

	[CompilerGenerated]
	public void set_BoneIndex(int value) { }

}

