namespace UI;

public class DateView : BaseDateView
{
	[SerializeField]
	private string _datePattern; //Field offset: 0x28

	public DateView() { }

	public virtual void Set(long milliseconds) { }

	public virtual void Set(DateTime date) { }

}

