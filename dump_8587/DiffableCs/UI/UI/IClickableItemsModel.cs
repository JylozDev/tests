namespace UI;

public interface IClickableItemsModel
{

	public IReadOnlyCollection<CompositeButtonView> Values
	{
		 get { } //Length: 0
	}

	public IReadOnlyCollection<CompositeButtonView> get_Values() { }

}

