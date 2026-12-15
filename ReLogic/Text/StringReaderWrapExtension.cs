using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace ReLogic.Text
{
	// Token: 0x02000012 RID: 18
	internal static class StringReaderWrapExtension
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00002E35 File Offset: 0x00001035
		internal static bool IsCultureSupported(CultureInfo culture)
		{
			return StringReaderWrapExtension.SUPPORTED_CULTURES.Contains(culture);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002E42 File Offset: 0x00001042
		internal static bool IsIgnoredCharacter(char character)
		{
			return character < ' ' && character != '\n';
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002E53 File Offset: 0x00001053
		internal static bool CanBreakBetween(char previousChar, char nextChar, CultureInfo culture)
		{
			return culture.LCID == StringReaderWrapExtension.SimplifiedChinese.LCID && !StringReaderWrapExtension.InvalidCharactersForLineEnd.Contains(previousChar) && !StringReaderWrapExtension.InvalidCharactersForLineStart.Contains(nextChar);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002E86 File Offset: 0x00001086
		internal static StringReaderWrapExtension.WrapScanMode GetModeForCharacter(char character)
		{
			if (StringReaderWrapExtension.IsIgnoredCharacter(character))
			{
				return StringReaderWrapExtension.WrapScanMode.None;
			}
			if (character == '\n')
			{
				return StringReaderWrapExtension.WrapScanMode.NewLine;
			}
			if (character == ' ')
			{
				return StringReaderWrapExtension.WrapScanMode.Space;
			}
			return StringReaderWrapExtension.WrapScanMode.Word;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002EA4 File Offset: 0x000010A4
		internal static string ReadUntilBreakable(this StringReader reader, CultureInfo culture)
		{
			StringBuilder stringBuilder = new StringBuilder();
			char c = (char)reader.Peek();
			StringReaderWrapExtension.WrapScanMode wrapScanMode = StringReaderWrapExtension.WrapScanMode.None;
			while (reader.Peek() > 0)
			{
				if (!StringReaderWrapExtension.IsIgnoredCharacter((char)reader.Peek()))
				{
					char previousChar = c;
					c = (char)reader.Peek();
					StringReaderWrapExtension.WrapScanMode wrapScanMode2 = wrapScanMode;
					wrapScanMode = StringReaderWrapExtension.GetModeForCharacter(c);
					if (!stringBuilder.IsEmpty() && wrapScanMode2 != wrapScanMode)
					{
						return stringBuilder.ToString();
					}
					if (stringBuilder.IsEmpty())
					{
						stringBuilder.Append((char)reader.Read());
					}
					else
					{
						if (StringReaderWrapExtension.CanBreakBetween(previousChar, c, culture))
						{
							return stringBuilder.ToString();
						}
						stringBuilder.Append((char)reader.Read());
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000032 RID: 50
		private static readonly HashSet<char> InvalidCharactersForLineStart = new HashSet<char>
		{
			'!',
			'%',
			')',
			',',
			'.',
			':',
			';',
			'?',
			']',
			'}',
			'¢',
			'°',
			'·',
			'’',
			'"',
			'"',
			'†',
			'‡',
			'›',
			'℃',
			'∶',
			'、',
			'。',
			'〃',
			'〆',
			'〕',
			'〗',
			'〞',
			'﹚',
			'﹜',
			'！',
			'＂',
			'％',
			'＇',
			'）',
			'，',
			'．',
			'：',
			'；',
			'？',
			'！',
			'］',
			'｝',
			'～',
			' ',
			'\n'
		};

		// Token: 0x04000033 RID: 51
		private static readonly HashSet<char> InvalidCharactersForLineEnd = new HashSet<char>
		{
			'$',
			'(',
			'£',
			'¥',
			'·',
			'‘',
			'"',
			'〈',
			'《',
			'「',
			'『',
			'【',
			'〔',
			'〖',
			'〝',
			'﹙',
			'﹛',
			'＄',
			'（',
			'．',
			'［',
			'｛',
			'￡',
			'￥'
		};

		// Token: 0x04000034 RID: 52
		private static readonly CultureInfo[] SUPPORTED_CULTURES = new CultureInfo[]
		{
			new CultureInfo("en-US"),
			new CultureInfo("de-DE"),
			new CultureInfo("it-IT"),
			new CultureInfo("fr-FR"),
			new CultureInfo("es-ES"),
			new CultureInfo("ru-RU"),
			new CultureInfo("zh-Hans"),
			new CultureInfo("pt-BR"),
			new CultureInfo("pl-PL")
		};

		// Token: 0x04000035 RID: 53
		private static readonly CultureInfo SimplifiedChinese = new CultureInfo("zh-Hans");

		// Token: 0x02000013 RID: 19
		internal enum WrapScanMode
		{
			// Token: 0x04000037 RID: 55
			Space,
			// Token: 0x04000038 RID: 56
			NewLine,
			// Token: 0x04000039 RID: 57
			Word,
			// Token: 0x0400003A RID: 58
			None
		}
	}
}
