namespace Game.Global.ContextActions;

public class ContextButtonWithCooldownUpdater : IUpdater
{
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly ButtonView _button; //Field offset: 0x20
	private readonly IText _text; //Field offset: 0x28
	private readonly Text<Int64> _textWithTimer; //Field offset: 0x30

	public ContextButtonWithCooldownUpdater(GeneralContextActionRules contextActionRules, INow now, ButtonView button, IText text, ReadOnly<Int64> textWithTimer) { }

	public override void Update() { }

}

