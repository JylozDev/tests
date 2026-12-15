namespace Game.Global;

public class GameLoadingStepsViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<StartLoadingStepViewDescription> _startLoadingSteps; //Field offset: 0x18
	[SerializeField]
	private List<LoadingStepViewDescription> _loadingSteps; //Field offset: 0x20
	private readonly Dictionary<GameStartStep, StartLoadingStepViewDescription> _startLoadingStepsByStep; //Field offset: 0x28
	private readonly Dictionary<LoadingState, LoadingStepViewDescription> _loadingStepsByState; //Field offset: 0x30
	[CompilerGenerated]
	[Range(0, 100)]
	[SerializeField]
	private int <StartLoadingShare>k__BackingField; //Field offset: 0x38

	public IReadOnlyDictionary<LoadingState, LoadingStepViewDescription> LoadingSteps
	{
		 get { } //Length: 5
	}

	public private int StartLoadingShare
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public IReadOnlyDictionary<GameStartStep, StartLoadingStepViewDescription> StartLoadingSteps
	{
		 get { } //Length: 5
	}

	public GameLoadingStepsViewDescription() { }

	public IReadOnlyDictionary<LoadingState, LoadingStepViewDescription> get_LoadingSteps() { }

	[CompilerGenerated]
	public int get_StartLoadingShare() { }

	public IReadOnlyDictionary<GameStartStep, StartLoadingStepViewDescription> get_StartLoadingSteps() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_StartLoadingShare(int value) { }

}

