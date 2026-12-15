namespace Game.Global.Mail.Updaters;

public class MailIndicationModelUpdater : IUpdater
{
	private const int _mailRecheckIntervalFrames = 30; //Field offset: 0x0
	private readonly MailboxModel _mailboxModel; //Field offset: 0x10
	private readonly Func<SkinCenterModel> _skinCenterModelProvider; //Field offset: 0x18
	private readonly MailIndicationModel _indicationModel; //Field offset: 0x20
	private MailAttachmentOwnedSkins _ownedSkins; //Field offset: 0x28
	private long _wasMailboxChangeTs; //Field offset: 0x30
	private int _framesUntilMailRecheck; //Field offset: 0x38

	public MailIndicationModelUpdater(MailboxModel mailboxModel, Func<SkinCenterModel> skinCenterModelProvider, MailIndicationModel indicationModel) { }

	private bool TryGetOwnedSkins(out MailAttachmentOwnedSkins ownedSkins) { }

	public override void Update() { }

}

