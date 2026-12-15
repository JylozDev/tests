namespace ClientCore.UrlSelectors;

public class RoundUrlSelector : IUrlSelector
{
	private readonly IReadOnlyList<String> _urls; //Field offset: 0x10
	private int _currentIndex; //Field offset: 0x18

	public RoundUrlSelector(IReadOnlyList<String> urls) { }

	public override string Get() { }

	public override void Next() { }

}

