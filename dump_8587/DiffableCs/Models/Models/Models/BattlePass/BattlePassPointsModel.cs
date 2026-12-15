namespace Models.Models.BattlePass;

public class BattlePassPointsModel
{
	private readonly IPrimitiveData<Int32> _points; //Field offset: 0x10
	private readonly IPrimitiveData<BattlePassDescription> _battlePass; //Field offset: 0x18

	public BattlePassPointsModel(BattlePassPointsData data) { }

	public void Clear() { }

	public void Dec(int points, long now) { }

	public int GetPoints(long now) { }

	public void Inc(int points, long now) { }

	public void Set(int points, long now) { }

	private void SetPoints(int points) { }

}

