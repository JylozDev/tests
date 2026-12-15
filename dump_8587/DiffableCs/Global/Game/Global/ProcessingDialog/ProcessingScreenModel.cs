namespace Game.Global.ProcessingDialog;

public class ProcessingScreenModel : ScreenModel
{
	private readonly HashSet<ProcessingKey> _requests; //Field offset: 0x18
	[CompilerGenerated]
	private LocalizedString <Description>k__BackingField; //Field offset: 0x20

	public private LocalizedString Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool HasRequests
	{
		 get { } //Length: 64
	}

	public ProcessingScreenModel() { }

	public void Add(ProcessingKey key, LocalizedString description) { }

	[CompilerGenerated]
	public LocalizedString get_Description() { }

	public bool get_HasRequests() { }

	public bool Has(ProcessingKey key) { }

	public void Remove(ProcessingKey key) { }

	[CompilerGenerated]
	private void set_Description(LocalizedString value) { }

}

