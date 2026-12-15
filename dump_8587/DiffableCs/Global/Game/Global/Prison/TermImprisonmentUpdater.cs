namespace Game.Global.Prison;

public class TermImprisonmentUpdater : IUpdater
{
	private readonly TermImprisonmentView _termImprisonmentView; //Field offset: 0x10
	private readonly Func<Int32> _sourceImprisonmentYears; //Field offset: 0x18
	private int _lastTerm; //Field offset: 0x20

	public TermImprisonmentUpdater(TermImprisonmentView termImprisonmentView, Func<Int32> sourceImprisonmentYears) { }

	public override void Update() { }

}

