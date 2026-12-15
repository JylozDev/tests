namespace Game.Global.UI.Carousel;

public class CarouselModel
{
	private readonly List<T> _items; //Field offset: 0x0
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0x0

	public T Current
	{
		 get { } //Length: 62
	}

	public private int Index
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public IReadOnlyList<T> Items
	{
		 get { } //Length: 5
	}

	public T Next
	{
		 get { } //Length: 71
	}

	public CarouselModel`1() { }

	public void Add(T item) { }

	public T get_Current() { }

	[CompilerGenerated]
	public int get_Index() { }

	public IReadOnlyList<T> get_Items() { }

	public T get_Next() { }

	public void Remove(T item) { }

	public void SelectNext() { }

	[CompilerGenerated]
	private void set_Index(int value) { }

}

