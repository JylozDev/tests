namespace UnityEngine.Playables;

[NativeHeader("Modules/Director/PlayableDirector.h")]
[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
[RequiredByNativeCode]
public class PlayableDirector : Behaviour, IExposedPropertyTable
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<PlayableDirector> played; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<PlayableDirector> paused; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<PlayableDirector> stopped; //Field offset: 0x28

	public event Action<PlayableDirector> paused
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<PlayableDirector> played
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<PlayableDirector> stopped
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public double duration
	{
		 get { } //Length: 118
	}

	public DirectorWrapMode extrapolationMode
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public double initialTime
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public PlayableAsset playableAsset
	{
		 get { } //Length: 258
		 set { } //Length: 186
	}

	public PlayableGraph playableGraph
	{
		 get { } //Length: 160
	}

	public bool playOnAwake
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public PlayState state
	{
		 get { } //Length: 118
	}

	public double time
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public DirectorUpdateMode timeUpdateMode
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public PlayableDirector() { }

	[CompilerGenerated]
	public void add_paused(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	public void add_played(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	public void add_stopped(Action<PlayableDirector> value) { }

	[NativeMethod("ClearBindingFor")]
	public void ClearGenericBinding(object key) { }

	private static void ClearGenericBinding_Injected(IntPtr _unity_self, IntPtr key) { }

	public override void ClearReferenceValue(PropertyName id) { }

	private static void ClearReferenceValue_Injected(IntPtr _unity_self, in PropertyName id) { }

	public void DeferredEvaluate() { }

	[NativeThrows]
	public void Evaluate() { }

	private static void Evaluate_Injected(IntPtr _unity_self) { }

	[NativeThrows]
	private void EvaluateNextFrame() { }

	private static void EvaluateNextFrame_Injected(IntPtr _unity_self) { }

	public double get_duration() { }

	private static double get_duration_Injected(IntPtr _unity_self) { }

	public DirectorWrapMode get_extrapolationMode() { }

	public double get_initialTime() { }

	private static double get_initialTime_Injected(IntPtr _unity_self) { }

	public PlayableAsset get_playableAsset() { }

	public PlayableGraph get_playableGraph() { }

	public bool get_playOnAwake() { }

	public PlayState get_state() { }

	public double get_time() { }

	private static double get_time_Injected(IntPtr _unity_self) { }

	public DirectorUpdateMode get_timeUpdateMode() { }

	private static DirectorUpdateMode get_timeUpdateMode_Injected(IntPtr _unity_self) { }

	[NativeMethod("GetBindingFor")]
	public object GetGenericBinding(object key) { }

	private static IntPtr GetGenericBinding_Injected(IntPtr _unity_self, IntPtr key) { }

	private PlayableGraph GetGraphHandle() { }

	private static void GetGraphHandle_Injected(IntPtr _unity_self, out PlayableGraph ret) { }

	private bool GetPlayOnAwake() { }

	private static bool GetPlayOnAwake_Injected(IntPtr _unity_self) { }

	private PlayState GetPlayState() { }

	private static PlayState GetPlayState_Injected(IntPtr _unity_self) { }

	public override object GetReferenceValue(PropertyName id, out bool idValid) { }

	private static IntPtr GetReferenceValue_Injected(IntPtr _unity_self, in PropertyName id, out bool idValid) { }

	private DirectorWrapMode GetWrapMode() { }

	private static DirectorWrapMode GetWrapMode_Injected(IntPtr _unity_self) { }

	[NativeMethod("HasBinding")]
	internal bool HasGenericBinding(object key) { }

	private static bool HasGenericBinding_Injected(IntPtr _unity_self, IntPtr key) { }

	private ScriptableObject Internal_GetPlayableAsset() { }

	private static IntPtr Internal_GetPlayableAsset_Injected(IntPtr _unity_self) { }

	[NativeThrows]
	private void Internal_SetGenericBinding(object key, object value) { }

	private static void Internal_SetGenericBinding_Injected(IntPtr _unity_self, IntPtr key, IntPtr value) { }

	public void Pause() { }

	private static void Pause_Injected(IntPtr _unity_self) { }

	internal void Play(FrameRate frameRate) { }

	public void Play(PlayableAsset asset) { }

	public void Play(PlayableAsset asset, DirectorWrapMode mode) { }

	[NativeThrows]
	public void Play() { }

	private static void Play_Injected(IntPtr _unity_self) { }

	[NativeThrows]
	private void PlayOnFrame(FrameRate frameRate) { }

	private static void PlayOnFrame_Injected(IntPtr _unity_self, in FrameRate frameRate) { }

	internal void ProcessPendingGraphChanges() { }

	private static void ProcessPendingGraphChanges_Injected(IntPtr _unity_self) { }

	[NativeThrows]
	public void RebindPlayableGraphOutputs() { }

	private static void RebindPlayableGraphOutputs_Injected(IntPtr _unity_self) { }

	[NativeThrows]
	public void RebuildGraph() { }

	private static void RebuildGraph_Injected(IntPtr _unity_self) { }

	[CompilerGenerated]
	public void remove_paused(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	public void remove_played(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	public void remove_stopped(Action<PlayableDirector> value) { }

	[NativeHeader("Runtime/Director/Core/DirectorManager.h")]
	[StaticAccessor("GetDirectorManager()", StaticAccessorType::Dot (0))]
	internal static void ResetFrameTiming() { }

	public void Resume() { }

	private static void Resume_Injected(IntPtr _unity_self) { }

	[RequiredByNativeCode]
	private void SendOnPlayableDirectorPause() { }

	[RequiredByNativeCode]
	private void SendOnPlayableDirectorPlay() { }

	[RequiredByNativeCode]
	private void SendOnPlayableDirectorStop() { }

	public void set_extrapolationMode(DirectorWrapMode value) { }

	public void set_initialTime(double value) { }

	private static void set_initialTime_Injected(IntPtr _unity_self, double value) { }

	public void set_playableAsset(PlayableAsset value) { }

	public void set_playOnAwake(bool value) { }

	public void set_time(double value) { }

	private static void set_time_Injected(IntPtr _unity_self, double value) { }

	public void set_timeUpdateMode(DirectorUpdateMode value) { }

	private static void set_timeUpdateMode_Injected(IntPtr _unity_self, DirectorUpdateMode value) { }

	public void SetGenericBinding(object key, object value) { }

	private void SetPlayableAsset(ScriptableObject asset) { }

	private static void SetPlayableAsset_Injected(IntPtr _unity_self, IntPtr asset) { }

	private void SetPlayOnAwake(bool on) { }

	private static void SetPlayOnAwake_Injected(IntPtr _unity_self, bool on) { }

	public override void SetReferenceValue(PropertyName id, object value) { }

	private static void SetReferenceValue_Injected(IntPtr _unity_self, in PropertyName id, IntPtr value) { }

	private void SetWrapMode(DirectorWrapMode mode) { }

	private static void SetWrapMode_Injected(IntPtr _unity_self, DirectorWrapMode mode) { }

	public void Stop() { }

	private static void Stop_Injected(IntPtr _unity_self) { }

}

