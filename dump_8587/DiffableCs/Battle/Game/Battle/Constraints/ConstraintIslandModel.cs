namespace Game.Battle.Constraints;

public class ConstraintIslandModel
{
	private readonly ConstraintIslandComponent _islandComponent; //Field offset: 0x10
	private bool _isAddedToSolver; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <HasConstraintsToSolve>k__BackingField; //Field offset: 0x19

	public bool HasConstraintsToSolve
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ConstraintIslandModel(ConstraintIslandComponent islandComponent) { }

	public void AddConstraintsToSolver(ConstraintSolverData constraintSolverData) { }

	[CompilerGenerated]
	public bool get_HasConstraintsToSolve() { }

	public void RemoveConstraintsFromSolver(ConstraintSolverData constraintSolverData) { }

	public void SetEnabled(ConstraintSolverData constraintSolverData, bool value) { }

}

