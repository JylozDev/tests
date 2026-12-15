namespace Tripolygon.UModelerX.Runtime;

public class TranslateEnvelopeCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private int <BoneIndex>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private EnvelopeBoneExtraData <envelopeBoneExtraData>k__BackingField; //Field offset: 0x60
	[SerializeField]
	private EnvelopeBoneExtraData backupEnvelopeData; //Field offset: 0x68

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

	public Vector3 CapsuleEnd
	{
		 get { } //Length: 41
		 set { } //Length: 40
	}

	public Vector3 CapsuleStart
	{
		 get { } //Length: 41
		 set { } //Length: 40
	}

	public EnvelopeBoneExtraData envelopeBoneExtraData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public float RadiusEnd
	{
		 get { } //Length: 28
		 set { } //Length: 30
	}

	public float RadiusInnerEnd
	{
		 get { } //Length: 28
		 set { } //Length: 30
	}

	public float RadiusInnerStart
	{
		 get { } //Length: 28
		 set { } //Length: 30
	}

	public float RadiusStart
	{
		 get { } //Length: 28
		 set { } //Length: 30
	}

	public TranslateEnvelopeCommand(UModelerXEditableMesh modelerMesh, int inBoneIndex) { }

	public TranslateEnvelopeCommand() { }

	public virtual void BackupData() { }

	public EnvelopeBoneExtraData get_BackupEnvelopeData() { }

	[CompilerGenerated]
	public int get_BoneIndex() { }

	public Vector3 get_CapsuleEnd() { }

	public Vector3 get_CapsuleStart() { }

	[CompilerGenerated]
	public EnvelopeBoneExtraData get_envelopeBoneExtraData() { }

	public float get_RadiusEnd() { }

	public float get_RadiusInnerEnd() { }

	public float get_RadiusInnerStart() { }

	public float get_RadiusStart() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public virtual void RestoreData() { }

	public void set_BackupEnvelopeData(EnvelopeBoneExtraData value) { }

	[CompilerGenerated]
	public void set_BoneIndex(int value) { }

	public void set_CapsuleEnd(Vector3 value) { }

	public void set_CapsuleStart(Vector3 value) { }

	[CompilerGenerated]
	public void set_envelopeBoneExtraData(EnvelopeBoneExtraData value) { }

	public void set_RadiusEnd(float value) { }

	public void set_RadiusInnerEnd(float value) { }

	public void set_RadiusInnerStart(float value) { }

	public void set_RadiusStart(float value) { }

	public void UpdateEnvelopeData() { }

}

