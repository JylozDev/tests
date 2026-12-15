namespace System.Text.Unicode;

[Nullable(0)]
[NullableContext(1)]
internal static class UnicodeRanges
{
	private static UnicodeRange _none; //Field offset: 0x0
	private static UnicodeRange _all; //Field offset: 0x8
	private static UnicodeRange _u0000; //Field offset: 0x10
	private static UnicodeRange _u0080; //Field offset: 0x18
	private static UnicodeRange _u0100; //Field offset: 0x20
	private static UnicodeRange _u0180; //Field offset: 0x28
	private static UnicodeRange _u0250; //Field offset: 0x30
	private static UnicodeRange _u02B0; //Field offset: 0x38
	private static UnicodeRange _u0300; //Field offset: 0x40
	private static UnicodeRange _u0370; //Field offset: 0x48
	private static UnicodeRange _u0400; //Field offset: 0x50
	private static UnicodeRange _u0500; //Field offset: 0x58
	private static UnicodeRange _u0530; //Field offset: 0x60
	private static UnicodeRange _u0590; //Field offset: 0x68
	private static UnicodeRange _u0600; //Field offset: 0x70
	private static UnicodeRange _u0700; //Field offset: 0x78
	private static UnicodeRange _u0750; //Field offset: 0x80
	private static UnicodeRange _u0780; //Field offset: 0x88
	private static UnicodeRange _u07C0; //Field offset: 0x90
	private static UnicodeRange _u0800; //Field offset: 0x98
	private static UnicodeRange _u0840; //Field offset: 0xA0
	private static UnicodeRange _u0860; //Field offset: 0xA8
	private static UnicodeRange _u0870; //Field offset: 0xB0
	private static UnicodeRange _u08A0; //Field offset: 0xB8
	private static UnicodeRange _u0900; //Field offset: 0xC0
	private static UnicodeRange _u0980; //Field offset: 0xC8
	private static UnicodeRange _u0A00; //Field offset: 0xD0
	private static UnicodeRange _u0A80; //Field offset: 0xD8
	private static UnicodeRange _u0B00; //Field offset: 0xE0
	private static UnicodeRange _u0B80; //Field offset: 0xE8
	private static UnicodeRange _u0C00; //Field offset: 0xF0
	private static UnicodeRange _u0C80; //Field offset: 0xF8
	private static UnicodeRange _u0D00; //Field offset: 0x100
	private static UnicodeRange _u0D80; //Field offset: 0x108
	private static UnicodeRange _u0E00; //Field offset: 0x110
	private static UnicodeRange _u0E80; //Field offset: 0x118
	private static UnicodeRange _u0F00; //Field offset: 0x120
	private static UnicodeRange _u1000; //Field offset: 0x128
	private static UnicodeRange _u10A0; //Field offset: 0x130
	private static UnicodeRange _u1100; //Field offset: 0x138
	private static UnicodeRange _u1200; //Field offset: 0x140
	private static UnicodeRange _u1380; //Field offset: 0x148
	private static UnicodeRange _u13A0; //Field offset: 0x150
	private static UnicodeRange _u1400; //Field offset: 0x158
	private static UnicodeRange _u1680; //Field offset: 0x160
	private static UnicodeRange _u16A0; //Field offset: 0x168
	private static UnicodeRange _u1700; //Field offset: 0x170
	private static UnicodeRange _u1720; //Field offset: 0x178
	private static UnicodeRange _u1740; //Field offset: 0x180
	private static UnicodeRange _u1760; //Field offset: 0x188
	private static UnicodeRange _u1780; //Field offset: 0x190
	private static UnicodeRange _u1800; //Field offset: 0x198
	private static UnicodeRange _u18B0; //Field offset: 0x1A0
	private static UnicodeRange _u1900; //Field offset: 0x1A8
	private static UnicodeRange _u1950; //Field offset: 0x1B0
	private static UnicodeRange _u1980; //Field offset: 0x1B8
	private static UnicodeRange _u19E0; //Field offset: 0x1C0
	private static UnicodeRange _u1A00; //Field offset: 0x1C8
	private static UnicodeRange _u1A20; //Field offset: 0x1D0
	private static UnicodeRange _u1AB0; //Field offset: 0x1D8
	private static UnicodeRange _u1B00; //Field offset: 0x1E0
	private static UnicodeRange _u1B80; //Field offset: 0x1E8
	private static UnicodeRange _u1BC0; //Field offset: 0x1F0
	private static UnicodeRange _u1C00; //Field offset: 0x1F8
	private static UnicodeRange _u1C50; //Field offset: 0x200
	private static UnicodeRange _u1C80; //Field offset: 0x208
	private static UnicodeRange _u1C90; //Field offset: 0x210
	private static UnicodeRange _u1CC0; //Field offset: 0x218
	private static UnicodeRange _u1CD0; //Field offset: 0x220
	private static UnicodeRange _u1D00; //Field offset: 0x228
	private static UnicodeRange _u1D80; //Field offset: 0x230
	private static UnicodeRange _u1DC0; //Field offset: 0x238
	private static UnicodeRange _u1E00; //Field offset: 0x240
	private static UnicodeRange _u1F00; //Field offset: 0x248
	private static UnicodeRange _u2000; //Field offset: 0x250
	private static UnicodeRange _u2070; //Field offset: 0x258
	private static UnicodeRange _u20A0; //Field offset: 0x260
	private static UnicodeRange _u20D0; //Field offset: 0x268
	private static UnicodeRange _u2100; //Field offset: 0x270
	private static UnicodeRange _u2150; //Field offset: 0x278
	private static UnicodeRange _u2190; //Field offset: 0x280
	private static UnicodeRange _u2200; //Field offset: 0x288
	private static UnicodeRange _u2300; //Field offset: 0x290
	private static UnicodeRange _u2400; //Field offset: 0x298
	private static UnicodeRange _u2440; //Field offset: 0x2A0
	private static UnicodeRange _u2460; //Field offset: 0x2A8
	private static UnicodeRange _u2500; //Field offset: 0x2B0
	private static UnicodeRange _u2580; //Field offset: 0x2B8
	private static UnicodeRange _u25A0; //Field offset: 0x2C0
	private static UnicodeRange _u2600; //Field offset: 0x2C8
	private static UnicodeRange _u2700; //Field offset: 0x2D0
	private static UnicodeRange _u27C0; //Field offset: 0x2D8
	private static UnicodeRange _u27F0; //Field offset: 0x2E0
	private static UnicodeRange _u2800; //Field offset: 0x2E8
	private static UnicodeRange _u2900; //Field offset: 0x2F0
	private static UnicodeRange _u2980; //Field offset: 0x2F8
	private static UnicodeRange _u2A00; //Field offset: 0x300
	private static UnicodeRange _u2B00; //Field offset: 0x308
	private static UnicodeRange _u2C00; //Field offset: 0x310
	private static UnicodeRange _u2C60; //Field offset: 0x318
	private static UnicodeRange _u2C80; //Field offset: 0x320
	private static UnicodeRange _u2D00; //Field offset: 0x328
	private static UnicodeRange _u2D30; //Field offset: 0x330
	private static UnicodeRange _u2D80; //Field offset: 0x338
	private static UnicodeRange _u2DE0; //Field offset: 0x340
	private static UnicodeRange _u2E00; //Field offset: 0x348
	private static UnicodeRange _u2E80; //Field offset: 0x350
	private static UnicodeRange _u2F00; //Field offset: 0x358
	private static UnicodeRange _u2FF0; //Field offset: 0x360
	private static UnicodeRange _u3000; //Field offset: 0x368
	private static UnicodeRange _u3040; //Field offset: 0x370
	private static UnicodeRange _u30A0; //Field offset: 0x378
	private static UnicodeRange _u3100; //Field offset: 0x380
	private static UnicodeRange _u3130; //Field offset: 0x388
	private static UnicodeRange _u3190; //Field offset: 0x390
	private static UnicodeRange _u31A0; //Field offset: 0x398
	private static UnicodeRange _u31C0; //Field offset: 0x3A0
	private static UnicodeRange _u31F0; //Field offset: 0x3A8
	private static UnicodeRange _u3200; //Field offset: 0x3B0
	private static UnicodeRange _u3300; //Field offset: 0x3B8
	private static UnicodeRange _u3400; //Field offset: 0x3C0
	private static UnicodeRange _u4DC0; //Field offset: 0x3C8
	private static UnicodeRange _u4E00; //Field offset: 0x3D0
	private static UnicodeRange _uA000; //Field offset: 0x3D8
	private static UnicodeRange _uA490; //Field offset: 0x3E0
	private static UnicodeRange _uA4D0; //Field offset: 0x3E8
	private static UnicodeRange _uA500; //Field offset: 0x3F0
	private static UnicodeRange _uA640; //Field offset: 0x3F8
	private static UnicodeRange _uA6A0; //Field offset: 0x400
	private static UnicodeRange _uA700; //Field offset: 0x408
	private static UnicodeRange _uA720; //Field offset: 0x410
	private static UnicodeRange _uA800; //Field offset: 0x418
	private static UnicodeRange _uA830; //Field offset: 0x420
	private static UnicodeRange _uA840; //Field offset: 0x428
	private static UnicodeRange _uA880; //Field offset: 0x430
	private static UnicodeRange _uA8E0; //Field offset: 0x438
	private static UnicodeRange _uA900; //Field offset: 0x440
	private static UnicodeRange _uA930; //Field offset: 0x448
	private static UnicodeRange _uA960; //Field offset: 0x450
	private static UnicodeRange _uA980; //Field offset: 0x458
	private static UnicodeRange _uA9E0; //Field offset: 0x460
	private static UnicodeRange _uAA00; //Field offset: 0x468
	private static UnicodeRange _uAA60; //Field offset: 0x470
	private static UnicodeRange _uAA80; //Field offset: 0x478
	private static UnicodeRange _uAAE0; //Field offset: 0x480
	private static UnicodeRange _uAB00; //Field offset: 0x488
	private static UnicodeRange _uAB30; //Field offset: 0x490
	private static UnicodeRange _uAB70; //Field offset: 0x498
	private static UnicodeRange _uABC0; //Field offset: 0x4A0
	private static UnicodeRange _uAC00; //Field offset: 0x4A8
	private static UnicodeRange _uD7B0; //Field offset: 0x4B0
	private static UnicodeRange _uF900; //Field offset: 0x4B8
	private static UnicodeRange _uFB00; //Field offset: 0x4C0
	private static UnicodeRange _uFB50; //Field offset: 0x4C8
	private static UnicodeRange _uFE00; //Field offset: 0x4D0
	private static UnicodeRange _uFE10; //Field offset: 0x4D8
	private static UnicodeRange _uFE20; //Field offset: 0x4E0
	private static UnicodeRange _uFE30; //Field offset: 0x4E8
	private static UnicodeRange _uFE50; //Field offset: 0x4F0
	private static UnicodeRange _uFE70; //Field offset: 0x4F8
	private static UnicodeRange _uFF00; //Field offset: 0x500
	private static UnicodeRange _uFFF0; //Field offset: 0x508

	public static UnicodeRange All
	{
		 get { } //Length: 91
	}

	public static UnicodeRange AlphabeticPresentationForms
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Arabic
	{
		 get { } //Length: 94
	}

	public static UnicodeRange ArabicExtendedA
	{
		 get { } //Length: 100
	}

	public static UnicodeRange ArabicExtendedB
	{
		 get { } //Length: 100
	}

	public static UnicodeRange ArabicPresentationFormsA
	{
		 get { } //Length: 100
	}

	public static UnicodeRange ArabicPresentationFormsB
	{
		 get { } //Length: 100
	}

	public static UnicodeRange ArabicSupplement
	{
		 get { } //Length: 97
	}

	public static UnicodeRange Armenian
	{
		 get { } //Length: 94
	}

	public static UnicodeRange Arrows
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Balinese
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Bamum
	{
		 get { } //Length: 100
	}

	public static UnicodeRange BasicLatin
	{
		 get { } //Length: 91
	}

	public static UnicodeRange Batak
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Bengali
	{
		 get { } //Length: 100
	}

	public static UnicodeRange BlockElements
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Bopomofo
	{
		 get { } //Length: 100
	}

	public static UnicodeRange BopomofoExtended
	{
		 get { } //Length: 100
	}

	public static UnicodeRange BoxDrawing
	{
		 get { } //Length: 100
	}

	public static UnicodeRange BraillePatterns
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Buginese
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Buhid
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Cham
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Cherokee
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CherokeeSupplement
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CjkCompatibility
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CjkCompatibilityForms
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CjkCompatibilityIdeographs
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CjkRadicalsSupplement
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CjkStrokes
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CjkSymbolsandPunctuation
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CjkUnifiedIdeographs
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CjkUnifiedIdeographsExtensionA
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CombiningDiacriticalMarks
	{
		 get { } //Length: 94
	}

	public static UnicodeRange CombiningDiacriticalMarksExtended
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CombiningDiacriticalMarksforSymbols
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CombiningDiacriticalMarksSupplement
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CombiningHalfMarks
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CommonIndicNumberForms
	{
		 get { } //Length: 100
	}

	public static UnicodeRange ControlPictures
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Coptic
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CurrencySymbols
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Cyrillic
	{
		 get { } //Length: 94
	}

	public static UnicodeRange CyrillicExtendedA
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CyrillicExtendedB
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CyrillicExtendedC
	{
		 get { } //Length: 100
	}

	public static UnicodeRange CyrillicSupplement
	{
		 get { } //Length: 94
	}

	public static UnicodeRange Devanagari
	{
		 get { } //Length: 100
	}

	public static UnicodeRange DevanagariExtended
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Dingbats
	{
		 get { } //Length: 100
	}

	public static UnicodeRange EnclosedAlphanumerics
	{
		 get { } //Length: 100
	}

	public static UnicodeRange EnclosedCjkLettersandMonths
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Ethiopic
	{
		 get { } //Length: 100
	}

	public static UnicodeRange EthiopicExtended
	{
		 get { } //Length: 100
	}

	public static UnicodeRange EthiopicExtendedA
	{
		 get { } //Length: 100
	}

	public static UnicodeRange EthiopicSupplement
	{
		 get { } //Length: 100
	}

	public static UnicodeRange GeneralPunctuation
	{
		 get { } //Length: 100
	}

	public static UnicodeRange GeometricShapes
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Georgian
	{
		 get { } //Length: 100
	}

	public static UnicodeRange GeorgianExtended
	{
		 get { } //Length: 100
	}

	public static UnicodeRange GeorgianSupplement
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Glagolitic
	{
		 get { } //Length: 100
	}

	public static UnicodeRange GreekandCoptic
	{
		 get { } //Length: 94
	}

	public static UnicodeRange GreekExtended
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Gujarati
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Gurmukhi
	{
		 get { } //Length: 100
	}

	public static UnicodeRange HalfwidthandFullwidthForms
	{
		 get { } //Length: 100
	}

	public static UnicodeRange HangulCompatibilityJamo
	{
		 get { } //Length: 100
	}

	public static UnicodeRange HangulJamo
	{
		 get { } //Length: 100
	}

	public static UnicodeRange HangulJamoExtendedA
	{
		 get { } //Length: 100
	}

	public static UnicodeRange HangulJamoExtendedB
	{
		 get { } //Length: 100
	}

	public static UnicodeRange HangulSyllables
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Hanunoo
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Hebrew
	{
		 get { } //Length: 94
	}

	public static UnicodeRange Hiragana
	{
		 get { } //Length: 100
	}

	public static UnicodeRange IdeographicDescriptionCharacters
	{
		 get { } //Length: 100
	}

	public static UnicodeRange IpaExtensions
	{
		 get { } //Length: 94
	}

	public static UnicodeRange Javanese
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Kanbun
	{
		 get { } //Length: 100
	}

	public static UnicodeRange KangxiRadicals
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Kannada
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Katakana
	{
		 get { } //Length: 100
	}

	public static UnicodeRange KatakanaPhoneticExtensions
	{
		 get { } //Length: 100
	}

	public static UnicodeRange KayahLi
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Khmer
	{
		 get { } //Length: 100
	}

	public static UnicodeRange KhmerSymbols
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Lao
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Latin1Supplement
	{
		 get { } //Length: 94
	}

	public static UnicodeRange LatinExtendedA
	{
		 get { } //Length: 94
	}

	public static UnicodeRange LatinExtendedAdditional
	{
		 get { } //Length: 100
	}

	public static UnicodeRange LatinExtendedB
	{
		 get { } //Length: 94
	}

	public static UnicodeRange LatinExtendedC
	{
		 get { } //Length: 100
	}

	public static UnicodeRange LatinExtendedD
	{
		 get { } //Length: 100
	}

	public static UnicodeRange LatinExtendedE
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Lepcha
	{
		 get { } //Length: 100
	}

	public static UnicodeRange LetterlikeSymbols
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Limbu
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Lisu
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Malayalam
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Mandaic
	{
		 get { } //Length: 100
	}

	public static UnicodeRange MathematicalOperators
	{
		 get { } //Length: 100
	}

	public static UnicodeRange MeeteiMayek
	{
		 get { } //Length: 100
	}

	public static UnicodeRange MeeteiMayekExtensions
	{
		 get { } //Length: 100
	}

	public static UnicodeRange MiscellaneousMathematicalSymbolsA
	{
		 get { } //Length: 100
	}

	public static UnicodeRange MiscellaneousMathematicalSymbolsB
	{
		 get { } //Length: 100
	}

	public static UnicodeRange MiscellaneousSymbols
	{
		 get { } //Length: 100
	}

	public static UnicodeRange MiscellaneousSymbolsandArrows
	{
		 get { } //Length: 100
	}

	public static UnicodeRange MiscellaneousTechnical
	{
		 get { } //Length: 100
	}

	public static UnicodeRange ModifierToneLetters
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Mongolian
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Myanmar
	{
		 get { } //Length: 100
	}

	public static UnicodeRange MyanmarExtendedA
	{
		 get { } //Length: 100
	}

	public static UnicodeRange MyanmarExtendedB
	{
		 get { } //Length: 100
	}

	public static UnicodeRange NewTaiLue
	{
		 get { } //Length: 100
	}

	public static UnicodeRange NKo
	{
		 get { } //Length: 100
	}

	public static UnicodeRange None
	{
		 get { } //Length: 77
	}

	public static UnicodeRange NumberForms
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Ogham
	{
		 get { } //Length: 100
	}

	public static UnicodeRange OlChiki
	{
		 get { } //Length: 100
	}

	public static UnicodeRange OpticalCharacterRecognition
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Oriya
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Phagspa
	{
		 get { } //Length: 100
	}

	public static UnicodeRange PhoneticExtensions
	{
		 get { } //Length: 100
	}

	public static UnicodeRange PhoneticExtensionsSupplement
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Rejang
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Runic
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Samaritan
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Saurashtra
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Sinhala
	{
		 get { } //Length: 100
	}

	public static UnicodeRange SmallFormVariants
	{
		 get { } //Length: 100
	}

	public static UnicodeRange SpacingModifierLetters
	{
		 get { } //Length: 94
	}

	public static UnicodeRange Specials
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Sundanese
	{
		 get { } //Length: 100
	}

	public static UnicodeRange SundaneseSupplement
	{
		 get { } //Length: 100
	}

	public static UnicodeRange SuperscriptsandSubscripts
	{
		 get { } //Length: 100
	}

	public static UnicodeRange SupplementalArrowsA
	{
		 get { } //Length: 100
	}

	public static UnicodeRange SupplementalArrowsB
	{
		 get { } //Length: 100
	}

	public static UnicodeRange SupplementalMathematicalOperators
	{
		 get { } //Length: 100
	}

	public static UnicodeRange SupplementalPunctuation
	{
		 get { } //Length: 100
	}

	public static UnicodeRange SylotiNagri
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Syriac
	{
		 get { } //Length: 94
	}

	public static UnicodeRange SyriacSupplement
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Tagalog
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Tagbanwa
	{
		 get { } //Length: 100
	}

	public static UnicodeRange TaiLe
	{
		 get { } //Length: 100
	}

	public static UnicodeRange TaiTham
	{
		 get { } //Length: 100
	}

	public static UnicodeRange TaiViet
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Tamil
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Telugu
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Thaana
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Thai
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Tibetan
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Tifinagh
	{
		 get { } //Length: 100
	}

	public static UnicodeRange UnifiedCanadianAboriginalSyllabics
	{
		 get { } //Length: 100
	}

	public static UnicodeRange UnifiedCanadianAboriginalSyllabicsExtended
	{
		 get { } //Length: 100
	}

	public static UnicodeRange Vai
	{
		 get { } //Length: 100
	}

	public static UnicodeRange VariationSelectors
	{
		 get { } //Length: 100
	}

	public static UnicodeRange VedicExtensions
	{
		 get { } //Length: 100
	}

	public static UnicodeRange VerticalForms
	{
		 get { } //Length: 100
	}

	public static UnicodeRange YijingHexagramSymbols
	{
		 get { } //Length: 100
	}

	public static UnicodeRange YiRadicals
	{
		 get { } //Length: 100
	}

	public static UnicodeRange YiSyllables
	{
		 get { } //Length: 100
	}

	private static UnicodeRange CreateEmptyRange(ref UnicodeRange range) { }

	private static UnicodeRange CreateRange(ref UnicodeRange range, char first, char last) { }

	public static UnicodeRange get_All() { }

	public static UnicodeRange get_AlphabeticPresentationForms() { }

	public static UnicodeRange get_Arabic() { }

	public static UnicodeRange get_ArabicExtendedA() { }

	public static UnicodeRange get_ArabicExtendedB() { }

	public static UnicodeRange get_ArabicPresentationFormsA() { }

	public static UnicodeRange get_ArabicPresentationFormsB() { }

	public static UnicodeRange get_ArabicSupplement() { }

	public static UnicodeRange get_Armenian() { }

	public static UnicodeRange get_Arrows() { }

	public static UnicodeRange get_Balinese() { }

	public static UnicodeRange get_Bamum() { }

	public static UnicodeRange get_BasicLatin() { }

	public static UnicodeRange get_Batak() { }

	public static UnicodeRange get_Bengali() { }

	public static UnicodeRange get_BlockElements() { }

	public static UnicodeRange get_Bopomofo() { }

	public static UnicodeRange get_BopomofoExtended() { }

	public static UnicodeRange get_BoxDrawing() { }

	public static UnicodeRange get_BraillePatterns() { }

	public static UnicodeRange get_Buginese() { }

	public static UnicodeRange get_Buhid() { }

	public static UnicodeRange get_Cham() { }

	public static UnicodeRange get_Cherokee() { }

	public static UnicodeRange get_CherokeeSupplement() { }

	public static UnicodeRange get_CjkCompatibility() { }

	public static UnicodeRange get_CjkCompatibilityForms() { }

	public static UnicodeRange get_CjkCompatibilityIdeographs() { }

	public static UnicodeRange get_CjkRadicalsSupplement() { }

	public static UnicodeRange get_CjkStrokes() { }

	public static UnicodeRange get_CjkSymbolsandPunctuation() { }

	public static UnicodeRange get_CjkUnifiedIdeographs() { }

	public static UnicodeRange get_CjkUnifiedIdeographsExtensionA() { }

	public static UnicodeRange get_CombiningDiacriticalMarks() { }

	public static UnicodeRange get_CombiningDiacriticalMarksExtended() { }

	public static UnicodeRange get_CombiningDiacriticalMarksforSymbols() { }

	public static UnicodeRange get_CombiningDiacriticalMarksSupplement() { }

	public static UnicodeRange get_CombiningHalfMarks() { }

	public static UnicodeRange get_CommonIndicNumberForms() { }

	public static UnicodeRange get_ControlPictures() { }

	public static UnicodeRange get_Coptic() { }

	public static UnicodeRange get_CurrencySymbols() { }

	public static UnicodeRange get_Cyrillic() { }

	public static UnicodeRange get_CyrillicExtendedA() { }

	public static UnicodeRange get_CyrillicExtendedB() { }

	public static UnicodeRange get_CyrillicExtendedC() { }

	public static UnicodeRange get_CyrillicSupplement() { }

	public static UnicodeRange get_Devanagari() { }

	public static UnicodeRange get_DevanagariExtended() { }

	public static UnicodeRange get_Dingbats() { }

	public static UnicodeRange get_EnclosedAlphanumerics() { }

	public static UnicodeRange get_EnclosedCjkLettersandMonths() { }

	public static UnicodeRange get_Ethiopic() { }

	public static UnicodeRange get_EthiopicExtended() { }

	public static UnicodeRange get_EthiopicExtendedA() { }

	public static UnicodeRange get_EthiopicSupplement() { }

	public static UnicodeRange get_GeneralPunctuation() { }

	public static UnicodeRange get_GeometricShapes() { }

	public static UnicodeRange get_Georgian() { }

	public static UnicodeRange get_GeorgianExtended() { }

	public static UnicodeRange get_GeorgianSupplement() { }

	public static UnicodeRange get_Glagolitic() { }

	public static UnicodeRange get_GreekandCoptic() { }

	public static UnicodeRange get_GreekExtended() { }

	public static UnicodeRange get_Gujarati() { }

	public static UnicodeRange get_Gurmukhi() { }

	public static UnicodeRange get_HalfwidthandFullwidthForms() { }

	public static UnicodeRange get_HangulCompatibilityJamo() { }

	public static UnicodeRange get_HangulJamo() { }

	public static UnicodeRange get_HangulJamoExtendedA() { }

	public static UnicodeRange get_HangulJamoExtendedB() { }

	public static UnicodeRange get_HangulSyllables() { }

	public static UnicodeRange get_Hanunoo() { }

	public static UnicodeRange get_Hebrew() { }

	public static UnicodeRange get_Hiragana() { }

	public static UnicodeRange get_IdeographicDescriptionCharacters() { }

	public static UnicodeRange get_IpaExtensions() { }

	public static UnicodeRange get_Javanese() { }

	public static UnicodeRange get_Kanbun() { }

	public static UnicodeRange get_KangxiRadicals() { }

	public static UnicodeRange get_Kannada() { }

	public static UnicodeRange get_Katakana() { }

	public static UnicodeRange get_KatakanaPhoneticExtensions() { }

	public static UnicodeRange get_KayahLi() { }

	public static UnicodeRange get_Khmer() { }

	public static UnicodeRange get_KhmerSymbols() { }

	public static UnicodeRange get_Lao() { }

	public static UnicodeRange get_Latin1Supplement() { }

	public static UnicodeRange get_LatinExtendedA() { }

	public static UnicodeRange get_LatinExtendedAdditional() { }

	public static UnicodeRange get_LatinExtendedB() { }

	public static UnicodeRange get_LatinExtendedC() { }

	public static UnicodeRange get_LatinExtendedD() { }

	public static UnicodeRange get_LatinExtendedE() { }

	public static UnicodeRange get_Lepcha() { }

	public static UnicodeRange get_LetterlikeSymbols() { }

	public static UnicodeRange get_Limbu() { }

	public static UnicodeRange get_Lisu() { }

	public static UnicodeRange get_Malayalam() { }

	public static UnicodeRange get_Mandaic() { }

	public static UnicodeRange get_MathematicalOperators() { }

	public static UnicodeRange get_MeeteiMayek() { }

	public static UnicodeRange get_MeeteiMayekExtensions() { }

	public static UnicodeRange get_MiscellaneousMathematicalSymbolsA() { }

	public static UnicodeRange get_MiscellaneousMathematicalSymbolsB() { }

	public static UnicodeRange get_MiscellaneousSymbols() { }

	public static UnicodeRange get_MiscellaneousSymbolsandArrows() { }

	public static UnicodeRange get_MiscellaneousTechnical() { }

	public static UnicodeRange get_ModifierToneLetters() { }

	public static UnicodeRange get_Mongolian() { }

	public static UnicodeRange get_Myanmar() { }

	public static UnicodeRange get_MyanmarExtendedA() { }

	public static UnicodeRange get_MyanmarExtendedB() { }

	public static UnicodeRange get_NewTaiLue() { }

	public static UnicodeRange get_NKo() { }

	public static UnicodeRange get_None() { }

	public static UnicodeRange get_NumberForms() { }

	public static UnicodeRange get_Ogham() { }

	public static UnicodeRange get_OlChiki() { }

	public static UnicodeRange get_OpticalCharacterRecognition() { }

	public static UnicodeRange get_Oriya() { }

	public static UnicodeRange get_Phagspa() { }

	public static UnicodeRange get_PhoneticExtensions() { }

	public static UnicodeRange get_PhoneticExtensionsSupplement() { }

	public static UnicodeRange get_Rejang() { }

	public static UnicodeRange get_Runic() { }

	public static UnicodeRange get_Samaritan() { }

	public static UnicodeRange get_Saurashtra() { }

	public static UnicodeRange get_Sinhala() { }

	public static UnicodeRange get_SmallFormVariants() { }

	public static UnicodeRange get_SpacingModifierLetters() { }

	public static UnicodeRange get_Specials() { }

	public static UnicodeRange get_Sundanese() { }

	public static UnicodeRange get_SundaneseSupplement() { }

	public static UnicodeRange get_SuperscriptsandSubscripts() { }

	public static UnicodeRange get_SupplementalArrowsA() { }

	public static UnicodeRange get_SupplementalArrowsB() { }

	public static UnicodeRange get_SupplementalMathematicalOperators() { }

	public static UnicodeRange get_SupplementalPunctuation() { }

	public static UnicodeRange get_SylotiNagri() { }

	public static UnicodeRange get_Syriac() { }

	public static UnicodeRange get_SyriacSupplement() { }

	public static UnicodeRange get_Tagalog() { }

	public static UnicodeRange get_Tagbanwa() { }

	public static UnicodeRange get_TaiLe() { }

	public static UnicodeRange get_TaiTham() { }

	public static UnicodeRange get_TaiViet() { }

	public static UnicodeRange get_Tamil() { }

	public static UnicodeRange get_Telugu() { }

	public static UnicodeRange get_Thaana() { }

	public static UnicodeRange get_Thai() { }

	public static UnicodeRange get_Tibetan() { }

	public static UnicodeRange get_Tifinagh() { }

	public static UnicodeRange get_UnifiedCanadianAboriginalSyllabics() { }

	public static UnicodeRange get_UnifiedCanadianAboriginalSyllabicsExtended() { }

	public static UnicodeRange get_Vai() { }

	public static UnicodeRange get_VariationSelectors() { }

	public static UnicodeRange get_VedicExtensions() { }

	public static UnicodeRange get_VerticalForms() { }

	public static UnicodeRange get_YijingHexagramSymbols() { }

	public static UnicodeRange get_YiRadicals() { }

	public static UnicodeRange get_YiSyllables() { }

}

