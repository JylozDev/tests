namespace Game.Global.ModalDialog;

public class NotificationValidationModel
{
	private readonly NotifyValidator _validator; //Field offset: 0x10

	public NotificationValidationModel(NotifyValidator validator) { }

	public bool Validate(string value, out IText error) { }

}

