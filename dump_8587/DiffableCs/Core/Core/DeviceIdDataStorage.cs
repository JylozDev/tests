namespace Core;

public class DeviceIdDataStorage : IDeviceIdDataStorage
{
	[CompilerGenerated]
	private struct <Load>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Exception, String>> <>t__builder; //Field offset: 0x8
		public DeviceIdDataStorage <>4__this; //Field offset: 0x10
		private object <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly string _path; //Field offset: 0x10
	private readonly IFile _file; //Field offset: 0x18
	private readonly IFormat _format; //Field offset: 0x20

	public DeviceIdDataStorage(string path, IFile file, IFormat format) { }

	public override IAwaiter<IEither`2<Exception, Boolean>> Exist() { }

	[AsyncStateMachine(typeof(<Load>d__5))]
	public override IAwaiter<IEither`2<Exception, String>> Load() { }

	public override IAwaiter<IEither`2<Exception, Unit>> Save(string deviceId) { }

}

