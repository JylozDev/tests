namespace Game.Global.Surrender;

public class SurrenderToFedsModelUpdater : IUpdater
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x20
	private readonly InputActions _inputActions; //Field offset: 0x28
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x30
	private readonly MailboxModel _mailboxModel; //Field offset: 0x38
	private readonly Func<SkinCenterModel> _skinCenterModelProvider; //Field offset: 0x40

	public SurrenderToFedsModelUpdater(InputModel inputModel, GlobalModel globalModel, NetworkStatusModel networkStatusModel, GlobalScreenContent globalScreenContent, InputActions inputActions, MailboxModel mailboxModel, Func<SkinCenterModel> skinCenterModelProvider) { }

	private bool HasUnclaimedRealmMail() { }

	public override void Update() { }

}

