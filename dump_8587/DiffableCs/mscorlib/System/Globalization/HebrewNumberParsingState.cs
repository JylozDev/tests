namespace System.Globalization;

internal enum HebrewNumberParsingState : int
{
	InvalidHebrewNumber = 0,
	NotHebrewDigit = 1,
	FoundEndOfHebrewNumber = 2,
	ContinueParsing = 3,
}

