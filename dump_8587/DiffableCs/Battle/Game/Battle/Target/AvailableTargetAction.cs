namespace Game.Battle.Target;

[Obsolete("Используйте TargetAction. Класс является устаревшей реализацией экшена")]
public class AvailableTargetAction : ITargetAction
{
	public readonly LocalizedString Tip; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Action <Action>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <Priority>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Pictogram>k__BackingField; //Field offset: 0x28

	public override Action Action
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private string Pictogram
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override int Priority
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AvailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority, string pictogram) { }

	public AvailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority) { }

	[CompilerGenerated]
	public override Action get_Action() { }

	[CompilerGenerated]
	public string get_Pictogram() { }

	[CompilerGenerated]
	public override int get_Priority() { }

	[CompilerGenerated]
	private void set_Pictogram(string value) { }

	[CompilerGenerated]
	public override void set_Priority(int value) { }

}

