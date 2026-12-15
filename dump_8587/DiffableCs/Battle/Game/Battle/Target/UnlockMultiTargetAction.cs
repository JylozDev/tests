namespace Game.Battle.Target;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class UnlockMultiTargetAction : IMultiTargetAction, ITargetAction
{
	private readonly int _validPriority; //Field offset: 0x10
	private readonly int _invalidPriority; //Field offset: 0x14
	private readonly Action<LocalizedString, PersonalNotificationActionIds> _invalidAction; //Field offset: 0x18
	private readonly TargetModel _targetModel; //Field offset: 0x20
	[CompilerGenerated]
	private readonly LocalizedString <InvalidDescription>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Priority>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsValid>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly ITargetActionItems <Items>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private LocalizedString <InvalidNotification>k__BackingField; //Field offset: 0x40

	public override Action Action
	{
		 get { } //Length: 202
	}

	public LocalizedString InvalidDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private LocalizedString InvalidNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsValid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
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

	public UnlockMultiTargetAction(TargetActionPriority validPriority, TargetActionPriority invalidPriority, Action<LocalizedString, PersonalNotificationActionIds> invalidAction, LocalizedString invalidDescription, TargetModel targetModel, UnlockTargetActionItems unlockTargetActionItems) { }

	[CompilerGenerated]
	private void <get_Action>b__24_0() { }

	public override Action get_Action() { }

	[CompilerGenerated]
	public LocalizedString get_InvalidDescription() { }

	[CompilerGenerated]
	public LocalizedString get_InvalidNotification() { }

	[CompilerGenerated]
	public bool get_IsValid() { }

	[CompilerGenerated]
	public override ITargetActionItems get_Items() { }

	[CompilerGenerated]
	public override int get_Priority() { }

	public void Invalid(LocalizedString invalidNotification) { }

	[CompilerGenerated]
	private void set_InvalidNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_IsValid(bool value) { }

	[CompilerGenerated]
	public override void set_Priority(int value) { }

	public void Valid() { }

}

