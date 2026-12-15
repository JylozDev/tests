namespace System.IO;

public static class File
{
	[CompilerGenerated]
	private struct <InternalReadAllBytesAsync>d__71 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		public FileStream fs; //Field offset: 0x20
		public int count; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private FileStream <>7__wrap1; //Field offset: 0x38
		private int <index>5__3; //Field offset: 0x40
		private Byte[] <bytes>5__4; //Field offset: 0x48
		private ConfiguredValueTaskAwaiter<Int32> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InternalReadAllBytesUnknownLengthAsync>d__72 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		public FileStream fs; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private Byte[] <rentedArray>5__2; //Field offset: 0x30
		private int <bytesRead>5__3; //Field offset: 0x38
		private ConfiguredValueTaskAwaiter<Int32> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InternalWriteAllBytesAsync>d__74 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string path; //Field offset: 0x20
		public Byte[] bytes; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private FileStream <fs>5__2; //Field offset: 0x38
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public static void AppendAllText(string path, string contents) { }

	public static void Copy(string sourceFileName, string destFileName, bool overwrite) { }

	public static FileStream Create(string path) { }

	public static FileStream Create(string path, int bufferSize) { }

	public static void Delete(string path) { }

	public static bool Exists(string path) { }

	public static FileAttributes GetAttributes(string path) { }

	public static DateTime GetLastWriteTime(string path) { }

	[AsyncStateMachine(typeof(<InternalReadAllBytesAsync>d__71))]
	private static Task<Byte[]> InternalReadAllBytesAsync(FileStream fs, int count, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<InternalReadAllBytesUnknownLengthAsync>d__72))]
	private static Task<Byte[]> InternalReadAllBytesUnknownLengthAsync(FileStream fs, CancellationToken cancellationToken) { }

	private static String[] InternalReadAllLines(string path, Encoding encoding) { }

	private static string InternalReadAllText(string path, Encoding encoding) { }

	private static void InternalWriteAllBytes(string path, Byte[] bytes) { }

	[AsyncStateMachine(typeof(<InternalWriteAllBytesAsync>d__74))]
	private static Task InternalWriteAllBytesAsync(string path, Byte[] bytes, CancellationToken cancellationToken) { }

	public static void Move(string sourceFileName, string destFileName) { }

	public static FileStream Open(string path, FileMode mode, FileAccess access, FileShare share) { }

	public static FileStream Open(string path, FileMode mode) { }

	public static FileStream OpenRead(string path) { }

	public static StreamReader OpenText(string path) { }

	public static FileStream OpenWrite(string path) { }

	public static Byte[] ReadAllBytes(string path) { }

	public static Task<Byte[]> ReadAllBytesAsync(string path, CancellationToken cancellationToken = null) { }

	private static Byte[] ReadAllBytesUnknownLength(FileStream fs) { }

	public static String[] ReadAllLines(string path) { }

	public static string ReadAllText(string path) { }

	public static void WriteAllBytes(string path, Byte[] bytes) { }

	public static Task WriteAllBytesAsync(string path, Byte[] bytes, CancellationToken cancellationToken = null) { }

	public static void WriteAllText(string path, string contents) { }

}

