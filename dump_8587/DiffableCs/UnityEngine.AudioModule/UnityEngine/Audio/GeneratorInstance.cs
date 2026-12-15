namespace UnityEngine.Audio;

public struct GeneratorInstance : IEquatable<GeneratorInstance>
{
	internal struct Configuration
	{
		internal Setup Setup; //Field offset: 0x0
		internal Properties Properties; //Field offset: 0x8
		internal DiscreteTime ReportedLength; //Field offset: 0x10
		internal bool IsFinite; //Field offset: 0x18
		internal bool IsRealtime; //Field offset: 0x19
		internal bool HasKnownLength; //Field offset: 0x1A

		public bool isRealtime
		{
			 get { } //Length: 5
		}

		public Nullable<DiscreteTime> length
		{
			 get { } //Length: 104
		}

		public bool get_isRealtime() { }

		public Nullable<DiscreteTime> get_length() { }

	}

	[NativeHeader("Modules/Audio/Public/ScriptableProcessors/ScriptBindings/GeneratorHandle.h")]
	[RequiredByNativeCode]
	public struct GeneratorHeader
	{
		internal ProcessorHeader Processor; //Field offset: 0x0
		internal Configuration Configuration; //Field offset: 0x38

	}

	internal interface ICapabilities
	{

		public bool isFinite
		{
			 get { } //Length: 0
		}

		public bool isRealtime
		{
			 get { } //Length: 0
		}

		public Nullable<DiscreteTime> length
		{
			 get { } //Length: 0
		}

		public bool get_isFinite() { }

		public bool get_isRealtime() { }

		public Nullable<DiscreteTime> get_length() { }

	}

	internal struct Properties
	{
		private byte m_Reserved; //Field offset: 0x0

	}

	[IsReadOnly]
	internal struct Setup
	{
		public readonly AudioSpeakerMode speakerMode; //Field offset: 0x0
		public readonly int sampleRate; //Field offset: 0x4

	}

	internal readonly ProcessorInstance m_ProcessorInstance; //Field offset: 0x0

	public override bool Equals(GeneratorInstance other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static ProcessorInstance op_Implicit(in GeneratorInstance generatorInstance) { }

}

