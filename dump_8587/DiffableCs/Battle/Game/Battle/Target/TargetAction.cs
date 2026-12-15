namespace Game.Battle.Target;

public class TargetAction : ITargetAction
{
	private readonly Action _validAction; //Field offset: 0x10
	private readonly int _validPriority; //Field offset: 0x18
	private readonly Action<LocalizedString, PersonalNotificationActionIds> _invalidAction; //Field offset: 0x20
	private readonly int _invalidPriority; //Field offset: 0x28
	private readonly PersonalNotificationActionIds _id; //Field offset: 0x2C
	[CompilerGenerated]
	private int <Priority>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private LocalizedString <Tip>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <Pictogram>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsValid>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <HasPointer>k__BackingField; //Field offset: 0x49
	[CompilerGenerated]
	private LocalizedString <InvalidNotification>k__BackingField; //Field offset: 0x50
	private LocalizedString _invalidDescription; //Field offset: 0x58
	private bool _showInvalidDescription; //Field offset: 0x60

	public override Action Action
	{
		 get { } //Length: 120
	}

	public private bool HasPointer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LocalizedString InvalidDescription
	{
		 get { } //Length: 14
		private set { } //Length: 13
	}

	private LocalizedString InvalidNotification
	{
		[CompilerGenerated]
		private get { } //Length: 5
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
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TargetAction(LocalizedString tip, Action validAction, TargetActionPriority validPriority, Action<LocalizedString, PersonalNotificationActionIds> invalidAction, TargetActionPriority invalidPriority, LocalizedString invalidDescription, string pictogram, PersonalNotificationActionIds id = 0) { }

	public TargetAction(LocalizedString tip, Action validAction, TargetActionPriority validPriority, Action<LocalizedString, PersonalNotificationActionIds> invalidAction, TargetActionPriority invalidPriority, LocalizedString invalidDescription, PersonalNotificationActionIds id = 0) { }

	[CompilerGenerated]
	private void <get_Action>b__37_0() { }

	public override Action get_Action() { }

	[CompilerGenerated]
	public bool get_HasPointer() { }

	public LocalizedString get_InvalidDescription() { }

	[CompilerGenerated]
	private LocalizedString get_InvalidNotification() { }

	[CompilerGenerated]
	public bool get_IsValid() { }

	[CompilerGenerated]
	public string get_Pictogram() { }

	[CompilerGenerated]
	public override int get_Priority() { }

	[CompilerGenerated]
	public LocalizedString get_Tip() { }

	public void Invalid(LocalizedString invalidNotification) { }

	public void Invalid(LocalizedString invalidNotification, bool showInvalidDescription) { }

	public void Invalid(LocalizedString invalidNotification, LocalizedString invalidDescription, bool showInvalidDescription = true) { }

	[CompilerGenerated]
	private void set_HasPointer(bool value) { }

	private void set_InvalidDescription(LocalizedString value) { }

	[CompilerGenerated]
	private void set_InvalidNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_IsValid(bool value) { }

	[CompilerGenerated]
	public void set_Pictogram(string value) { }

	[CompilerGenerated]
	public override void set_Priority(int value) { }

	[CompilerGenerated]
	public void set_Tip(LocalizedString value) { }

	public void SetPointer(bool isActive) { }

	public void Valid() { }

	public void Validate(LocalizedString invalidNotification, LocalizedString invalidDescription = null) { }

}

