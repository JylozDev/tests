namespace Game.Battle.Interaction.Custom;

public abstract class CustomInteractionView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Hint>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private TargetActionPriority <Priority>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Min(0)]
	[SerializeField]
	[Tooltip("Seconds")]
	private float <Cooldown>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Optional. Varies by player's Gender switch")]
	private Event <InteractSound>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private CustomInteractionSoundSource <InteractSoundSource>k__BackingField; //Field offset: 0x48

	public private float Cooldown
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public override bool HideOnCooldown
	{
		 get { } //Length: 3
	}

	public private LocalizedString Hint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event InteractSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CustomInteractionSoundSource InteractSoundSource
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override bool IsBusy
	{
		 get { } //Length: 3
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetActionPriority Priority
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected CustomInteractionView() { }

	public abstract void CustomAction() { }

	[CompilerGenerated]
	public float get_Cooldown() { }

	public override bool get_HideOnCooldown() { }

	[CompilerGenerated]
	public LocalizedString get_Hint() { }

	[CompilerGenerated]
	public Event get_InteractSound() { }

	[CompilerGenerated]
	public CustomInteractionSoundSource get_InteractSoundSource() { }

	public override bool get_IsBusy() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public TargetActionPriority get_Priority() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_Cooldown(float value) { }

	[CompilerGenerated]
	private void set_Hint(LocalizedString value) { }

	[CompilerGenerated]
	private void set_InteractSound(Event value) { }

	[CompilerGenerated]
	private void set_InteractSoundSource(CustomInteractionSoundSource value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Priority(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

}

