namespace Game.Targets;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public interface ITargetActionItem
{

	public Action Action
	{
		 get { } //Length: 0
	}

	public LocalizedString Hint
	{
		 get { } //Length: 0
	}

	public bool IsHintActive
	{
		 get { } //Length: 0
	}

	public string Pictogram
	{
		 get { } //Length: 0
	}

	public Action get_Action() { }

	public LocalizedString get_Hint() { }

	public bool get_IsHintActive() { }

	public string get_Pictogram() { }

}

