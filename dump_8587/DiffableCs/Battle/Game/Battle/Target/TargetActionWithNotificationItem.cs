namespace Game.Battle.Target;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class TargetActionWithNotificationItem : ITargetActionItem
{
	private readonly Action _validAction; //Field offset: 0x10
	private readonly Action<LocalizedString, PersonalNotificationActionIds> _invalidAction; //Field offset: 0x18
	private LocalizedString _invalidNotification; //Field offset: 0x20
	[CompilerGenerated]
	private readonly LocalizedString <Hint>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Pictogram>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsHintActive>k__BackingField; //Field offset: 0x38

	public override Action Action
	{
		 get { } //Length: 121
	}

	public override LocalizedString Hint
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private override bool IsHintActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override string Pictogram
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TargetActionWithNotificationItem(LocalizedString hint, string pictogram, Action validAction, Action<LocalizedString, PersonalNotificationActionIds> invalidAction) { }

	public TargetActionWithNotificationItem(LocalizedString hint, Action validAction, Action<LocalizedString, PersonalNotificationActionIds> invalidAction) { }

	public override Action get_Action() { }

	[CompilerGenerated]
	public override LocalizedString get_Hint() { }

	[CompilerGenerated]
	public override bool get_IsHintActive() { }

	[CompilerGenerated]
	public override string get_Pictogram() { }

	private void InvokeInvalid() { }

	[CompilerGenerated]
	private void set_IsHintActive(bool value) { }

	[CompilerGenerated]
	public void set_Pictogram(string value) { }

	public void Validate(LocalizedString invalidNotification, bool isHintActive) { }

	public void Validate(LocalizedString invalidNotification) { }

}

