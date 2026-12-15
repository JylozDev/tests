namespace Game.Global.UI;

public class LogDateView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private DateView <Date>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private EnumStateElement<DateType> _dateState; //Field offset: 0x28

	public private DateView Date
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LogDateView() { }

	[CompilerGenerated]
	public DateView get_Date() { }

	[CompilerGenerated]
	private void set_Date(DateView value) { }

	public void SetDate(DateTime date, DateTime currentDate) { }

}

