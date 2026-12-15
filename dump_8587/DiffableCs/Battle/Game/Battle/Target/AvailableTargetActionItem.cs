namespace Game.Battle.Target;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class AvailableTargetActionItem : ITargetActionItem
{
	[CompilerGenerated]
	private readonly LocalizedString <Hint>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Action <Action>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Pictogram>k__BackingField; //Field offset: 0x20

	public override Action Action
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override LocalizedString Hint
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsHintActive
	{
		 get { } //Length: 3
	}

	public override string Pictogram
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AvailableTargetActionItem(LocalizedString hint, Action action, string pictogram = "") { }

	[CompilerGenerated]
	public override Action get_Action() { }

	[CompilerGenerated]
	public override LocalizedString get_Hint() { }

	public override bool get_IsHintActive() { }

	[CompilerGenerated]
	public override string get_Pictogram() { }

	[CompilerGenerated]
	public void set_Pictogram(string value) { }

}

