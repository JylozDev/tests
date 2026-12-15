namespace Game.Targets;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public interface IMultiTargetAction : ITargetAction
{

	public ITargetActionItems Items
	{
		 get { } //Length: 0
	}

	public ITargetActionItems get_Items() { }

}

