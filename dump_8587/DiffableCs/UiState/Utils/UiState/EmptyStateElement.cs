namespace Utils.UiState;

public class EmptyStateElement : StateElementBase
{
	private static EmptyStateElement _element; //Field offset: 0x0

	public static EmptyStateElement Element
	{
		 get { } //Length: 188
	}

	public virtual int MaxState
	{
		 get { } //Length: 3
	}

	public virtual string StateName
	{
		 get { } //Length: 18
	}

	public EmptyStateElement() { }

	public virtual void ApplyStateToTarget(int index) { }

	public virtual void ApplyStateToTarget(string stateName) { }

	public static EmptyStateElement get_Element() { }

	public virtual int get_MaxState() { }

	public virtual string get_StateName() { }

	public virtual bool IsStatesExists() { }

	public virtual void SetState(string stateName) { }

	public virtual void TakeTargetToState(int index) { }

	public virtual void TakeTargetToState(string stateName) { }

}

