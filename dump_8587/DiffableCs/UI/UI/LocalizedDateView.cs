namespace UI;

public class LocalizedDateView : BaseDateView
{
	[SerializeField]
	private LocalizedString _datePattern; //Field offset: 0x28

	public LocalizedDateView() { }

	public virtual void Set(long milliseconds) { }

	public virtual void Set(DateTime date) { }

}

