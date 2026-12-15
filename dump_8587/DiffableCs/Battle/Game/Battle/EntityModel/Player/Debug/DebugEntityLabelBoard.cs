namespace Game.Battle.EntityModel.Player.Debug;

public class DebugEntityLabelBoard
{
	private const float DistanceFadeStart = 0,5; //Field offset: 0x0
	private const float ConeFadeStart = 0,6; //Field offset: 0x0
	private const float LabelHeight = 0,2; //Field offset: 0x0
	private readonly List<DebugEntityLabel> _labels; //Field offset: 0x10
	private readonly HashSet<Int32> _claimedIds; //Field offset: 0x18
	private readonly StringBuilder _builder; //Field offset: 0x20
	private readonly GUIStyle _style; //Field offset: 0x28

	public IReadOnlyList<DebugEntityLabel> Labels
	{
		 get { } //Length: 5
	}

	public DebugEntityLabelBoard() { }

	private void AppendLabel(DebugEntityLabel label, float alpha) { }

	public DebugEntityLabel Begin(DebugEntityLabelCategory category, string title, Vector3 position) { }

	public void Claim(int id) { }

	public void Clear() { }

	private void DrawLabel(DebugEntityLabel label, float alpha) { }

	public void Flush(Vector3 cameraPosition, Vector3 cameraForward, float maxDistance, float coneHalfAngle) { }

	public IReadOnlyList<DebugEntityLabel> get_Labels() { }

	public bool IsClaimed(int id) { }

}

