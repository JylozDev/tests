namespace Game.Battle.Target;

[Obsolete("Используйте TargetAction. Класс является устаревшей реализацией экшена")]
public class UnavailableTargetAction : ITargetAction
{
	[CompilerGenerated]
	private readonly LocalizedString <Tip>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Action <Action>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <Priority>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly LocalizedString <InvalidDescription>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Pictogram>k__BackingField; //Field offset: 0x30

	public override Action Action
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocalizedString InvalidDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Pictogram
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override int Priority
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LocalizedString Tip
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UnavailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority, LocalizedString invalidDescription, string pictogram) { }

	public UnavailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority, LocalizedString invalidDescription) { }

	[CompilerGenerated]
	public override Action get_Action() { }

	[CompilerGenerated]
	public LocalizedString get_InvalidDescription() { }

	[CompilerGenerated]
	public string get_Pictogram() { }

	[CompilerGenerated]
	public override int get_Priority() { }

	[CompilerGenerated]
	public LocalizedString get_Tip() { }

	[CompilerGenerated]
	public void set_Pictogram(string value) { }

	[CompilerGenerated]
	public override void set_Priority(int value) { }

}

