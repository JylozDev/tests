namespace System.Data;

public enum ConflictOption : int
{
	CompareAllSearchableValues = 1,
	CompareRowVersion = 2,
	OverwriteChanges = 3,
}

