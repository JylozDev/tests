namespace Models.Models.WeaponReload;

public class WeaponReloadModel
{
	private readonly IPrimitiveData<WeaponReloadStateDescription> _state; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x18

	public long EndTs
	{
		 get { } //Length: 70
	}

	public bool IsInProcess
	{
		 get { } //Length: 170
	}

	public WeaponReloadStateDescription State
	{
		 get { } //Length: 181
	}

	public WeaponReloadModel(IPrimitiveData<WeaponReloadStateDescription> state, IPrimitiveData<Int64> endTs) { }

	public bool CheckReload(bool isAimed, AimStateDescription aimState, bool isSprintActive, bool isSprintInTransition, bool isFireInProcess, bool isMeleeAttackActive) { }

	public bool CheckReload(AimingModel aimingModel, AimStateModel aimStateModel, SprintModel sprintModel, FireModel fireModel, MeleeAttackModel meleeAttackModel) { }

	public long get_EndTs() { }

	public bool get_IsInProcess() { }

	public WeaponReloadStateDescription get_State() { }

	public void SetState(WeaponReloadStateDescription state, long endTs) { }

	public void Stop() { }

}

