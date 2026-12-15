namespace Game.Battle.Target;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class TargetActionItem : ITargetActionItem
{
	private readonly Action _validAction; //Field offset: 0x10
	private readonly Action _invalidAction; //Field offset: 0x18
	private readonly Func<Boolean> _isValid; //Field offset: 0x20
	[CompilerGenerated]
	private readonly LocalizedString <Hint>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Pictogram>k__BackingField; //Field offset: 0x30

	public override Action Action
	{
		 get { } //Length: 61
	}

	public override LocalizedString Hint
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsHintActive
	{
		 get { } //Length: 37
	}

	public override string Pictogram
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TargetActionItem(LocalizedString hint, Action validAction, Action invalidAction, Func<Boolean> isValid) { }

	public TargetActionItem(LocalizedString hint, string pictogram, Action validAction, Action invalidAction, Func<Boolean> isValid) { }

	public override Action get_Action() { }

	[CompilerGenerated]
	public override LocalizedString get_Hint() { }

	public override bool get_IsHintActive() { }

	[CompilerGenerated]
	public override string get_Pictogram() { }

	[CompilerGenerated]
	public void set_Pictogram(string value) { }

}

