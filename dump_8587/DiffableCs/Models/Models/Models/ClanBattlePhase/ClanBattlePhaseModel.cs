namespace Models.Models.ClanBattlePhase;

public class ClanBattlePhaseModel
{
	private readonly IPrimitiveData<ClanBattlePhaseDescription> _phase; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x18

	public long EndTs
	{
		 get { } //Length: 70
	}

	public ClanBattlePhaseDescription Phase
	{
		 get { } //Length: 181
	}

	public ClanBattlePhaseModel(IPrimitiveData<ClanBattlePhaseDescription> phase, IPrimitiveData<Int64> endTs) { }

	public void Clear() { }

	public long get_EndTs() { }

	public ClanBattlePhaseDescription get_Phase() { }

	public void Set(ClanBattlePhaseDescription phaseDescription, long phaseEndTs) { }

}

