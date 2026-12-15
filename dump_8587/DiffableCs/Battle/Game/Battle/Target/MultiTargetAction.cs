namespace Game.Battle.Target;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class MultiTargetAction : IMultiTargetAction, ITargetAction
{
	private readonly TargetModel _targetModel; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ITargetActionItems <Items>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <Priority>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private LocalizedString <InvalidDescription>k__BackingField; //Field offset: 0x28

	public override Action Action
	{
		 get { } //Length: 117
	}

	public LocalizedString InvalidDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override ITargetActionItems Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int Priority
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public MultiTargetAction(TargetActionPriority priority, ITargetActionItems items, TargetModel targetModel) { }

	public MultiTargetAction(ITargetActionItems items, TargetModel targetModel) { }

	public override Action get_Action() { }

	[CompilerGenerated]
	public LocalizedString get_InvalidDescription() { }

	[CompilerGenerated]
	public override ITargetActionItems get_Items() { }

	[CompilerGenerated]
	public override int get_Priority() { }

	[CompilerGenerated]
	public void set_InvalidDescription(LocalizedString value) { }

	[CompilerGenerated]
	public override void set_Priority(int value) { }

}

