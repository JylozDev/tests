namespace UI.Paginator;

public interface IPaginatorModel
{

	public int PageIndex
	{
		 get { } //Length: 0
	}

	public int TotalPages
	{
		 get { } //Length: 0
	}

	public int get_PageIndex() { }

	public int get_TotalPages() { }

	public void GoTo(int pageIndex) { }

	public void Next() { }

	public void Previous() { }

}

