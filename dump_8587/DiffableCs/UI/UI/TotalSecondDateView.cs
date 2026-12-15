namespace UI;

public class TotalSecondDateView : BaseDateView
{
	private const string _datePattern = "ss"; //Field offset: 0x0
	[SerializeField]
	private TextLabel<String> _time; //Field offset: 0x28

	public TotalSecondDateView() { }

	public virtual void Set(long milliseconds) { }

	public virtual void Set(DateTime date) { }

}

