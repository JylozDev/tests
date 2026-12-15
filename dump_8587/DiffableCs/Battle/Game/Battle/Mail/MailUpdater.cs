namespace Game.Battle.Mail;

public class MailUpdater : IUpdater
{
	private readonly MailIndicationModel _indicationModel; //Field offset: 0x10
	private readonly GameObject _mailContainer; //Field offset: 0x18
	private Nullable<Boolean> _isContainerActive; //Field offset: 0x20

	public MailUpdater(MailIndicationModel indicationModel, GameObject mailContainer) { }

	public override void Update() { }

}

