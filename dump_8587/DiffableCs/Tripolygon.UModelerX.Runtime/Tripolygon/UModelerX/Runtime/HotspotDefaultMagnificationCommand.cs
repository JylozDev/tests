namespace Tripolygon.UModelerX.Runtime;

public class HotspotDefaultMagnificationCommand : HotspotCommand
{
	[SerializeField]
	public float NewMagnification; //Field offset: 0x40
	[SerializeField]
	private float OldMagnification; //Field offset: 0x44

	public HotspotDefaultMagnificationCommand() { }

	public virtual void BackupData() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public void UpdateMagnification(float newMagnification) { }

}

