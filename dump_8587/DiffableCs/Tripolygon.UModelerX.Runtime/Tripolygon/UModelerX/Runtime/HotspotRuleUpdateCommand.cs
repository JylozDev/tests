namespace Tripolygon.UModelerX.Runtime;

public class HotspotRuleUpdateCommand : HotspotCommand
{
	[SerializeField]
	public HotspotRule UpdateRule; //Field offset: 0x40

	public HotspotRuleUpdateCommand() { }

	public virtual void BackupData() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

}

