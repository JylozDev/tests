namespace Game.Battle.Target;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class WrapperTargetActionItem : ITargetActionItem
{
	private readonly TargetAction _targetAction; //Field offset: 0x10

	public override Action Action
	{
		 get { } //Length: 139
	}

	public override LocalizedString Hint
	{
		 get { } //Length: 27
	}

	public override bool IsHintActive
	{
		 get { } //Length: 991
	}

	public override string Pictogram
	{
		 get { } //Length: 27
	}

	public WrapperTargetActionItem(TargetAction targetAction) { }

	public override Action get_Action() { }

	public override LocalizedString get_Hint() { }

	public override bool get_IsHintActive() { }

	public override string get_Pictogram() { }

}

