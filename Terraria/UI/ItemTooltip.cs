using System;
using Terraria.Localization;

namespace Terraria.UI
{
	// Token: 0x02000271 RID: 625
	public class ItemTooltip
	{
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x00538CB6 File Offset: 0x00536EB6
		public int Lines
		{
			get
			{
				this.ValidateTooltip();
				if (this._tooltipLines == null)
				{
					return 0;
				}
				return this._tooltipLines.Length;
			}
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x00003B7A File Offset: 0x00001D7A
		private ItemTooltip()
		{
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x00538CD0 File Offset: 0x00536ED0
		private ItemTooltip(string key)
		{
			this._text = Language.GetText(key);
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x00538CE4 File Offset: 0x00536EE4
		public static ItemTooltip FromLanguageKey(string key)
		{
			return new ItemTooltip(key);
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x00538CEC File Offset: 0x00536EEC
		public string GetLine(int line)
		{
			this.ValidateTooltip();
			return this._tooltipLines[line];
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x00538CFC File Offset: 0x00536EFC
		private ItemTooltip(string[] hardcodedLines)
		{
			this._validatorKey = ItemTooltip._neverUpdateHack;
			this._tooltipLines = hardcodedLines;
			this._processedText = string.Join("\n", hardcodedLines);
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x00538D27 File Offset: 0x00536F27
		public static ItemTooltip FromHardcodedText(params string[] text)
		{
			return new ItemTooltip(text);
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x00538D30 File Offset: 0x00536F30
		private void ValidateTooltip()
		{
			if (this._validatorKey == ItemTooltip._neverUpdateHack)
			{
				return;
			}
			if (this._validatorKey != ItemTooltip._globalValidatorKey)
			{
				this._validatorKey = ItemTooltip._globalValidatorKey;
				if (this._text == null || !this._text.HasValue)
				{
					this._tooltipLines = null;
					this._processedText = string.Empty;
					return;
				}
				string value = this._text.Value;
				this._tooltipLines = value.Split(new char[]
				{
					'\n'
				});
				this._processedText = value;
			}
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x00538DB5 File Offset: 0x00536FB5
		public static void InvalidateTooltips()
		{
			ItemTooltip._globalValidatorKey += 1UL;
			if (ItemTooltip._globalValidatorKey == 18446744073709551615UL)
			{
				ItemTooltip._globalValidatorKey = 0UL;
			}
		}

		// Token: 0x04001A5E RID: 6750
		public static readonly ItemTooltip None = new ItemTooltip();

		// Token: 0x04001A5F RID: 6751
		private static ulong _globalValidatorKey = 1UL;

		// Token: 0x04001A60 RID: 6752
		private static readonly ulong _neverUpdateHack = ulong.MaxValue;

		// Token: 0x04001A61 RID: 6753
		private string[] _tooltipLines;

		// Token: 0x04001A62 RID: 6754
		private ulong _validatorKey;

		// Token: 0x04001A63 RID: 6755
		private readonly LocalizedText _text;

		// Token: 0x04001A64 RID: 6756
		private string _processedText;
	}
}
