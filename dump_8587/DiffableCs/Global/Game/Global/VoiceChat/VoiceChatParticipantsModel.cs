namespace Game.Global.VoiceChat;

public class VoiceChatParticipantsModel : IEnumerable<VoiceChatRoomParticipantModel>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__9 : IEnumerator<VoiceChatRoomParticipantModel>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private VoiceChatRoomParticipantModel <>2__current; //Field offset: 0x18
		public VoiceChatParticipantsModel <>4__this; //Field offset: 0x20
		private IEnumerator<KeyValuePair`2<ProductUserId, VoiceChatRoomParticipantModel>> <>7__wrap1; //Field offset: 0x28

		private override VoiceChatRoomParticipantModel System.Collections.Generic.IEnumerator<Game.Global.VoiceChat.VoiceChatRoomParticipantModel>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetEnumerator>d__9(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override VoiceChatRoomParticipantModel System.Collections.Generic.IEnumerator<Game.Global.VoiceChat.VoiceChatRoomParticipantModel>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly ConcurrentDictionary<ProductUserId, VoiceChatRoomParticipantModel> _participantIdToModels; //Field offset: 0x10
	private readonly ConcurrentDictionary<String, VoiceChatRoomParticipantModel> _participantStringIdToModels; //Field offset: 0x18

	public VoiceChatParticipantsModel() { }

	public void Add(VoiceChatRoomParticipantModel participantModel) { }

	public void Clear() { }

	public bool Contains(ProductUserId productUserId) { }

	public bool Contains(string productUserIdString) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__9))]
	public override IEnumerator<VoiceChatRoomParticipantModel> GetEnumerator() { }

	public void Remove(VoiceChatRoomParticipantModel participantModel) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetParticipant(ProductUserId productUserId, out VoiceChatRoomParticipantModel participantModel) { }

	public bool TryGetParticipant(string productUserIdString, out VoiceChatRoomParticipantModel participantModel) { }

}

