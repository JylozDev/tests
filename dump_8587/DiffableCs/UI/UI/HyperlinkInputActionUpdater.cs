namespace UI;

public class HyperlinkInputActionUpdater : IUpdater
{
	private readonly TextHyperlinkView _view; //Field offset: 0x10
	private readonly Action<String> _action; //Field offset: 0x18

	public HyperlinkInputActionUpdater(TextHyperlinkView view, Action<String> action) { }

	public override void Update() { }

}

