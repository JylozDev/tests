namespace Game.Battle.VoiceChat;

public class VoiceChatBattleDebugView : MonoBehaviour
{
	[SerializeField]
	private TMP_Text _additionalText; //Field offset: 0x20
	[SerializeField]
	[Space]
	private Transform _participantsGroupContainer; //Field offset: 0x28
	[SerializeField]
	private VoiceChatBattleParticipantDebugView _participantDebugView; //Field offset: 0x30
	private readonly List<VoiceChatBattleParticipantDebugView> _participantDebugViews; //Field offset: 0x38

	public VoiceChatBattleDebugView() { }

	public Span<VoiceChatBattleParticipantDebugView> GetViews(int requiredCount) { }

	private void OnValidate() { }

	public void SetAdditionalText(string additionalText) { }

}

