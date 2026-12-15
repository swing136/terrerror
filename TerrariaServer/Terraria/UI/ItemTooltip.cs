using System;
using Terraria.Localization;

namespace Terraria.UI
{
	// Token: 0x02000230 RID: 560
	public class ItemTooltip
	{
		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06001DEF RID: 7663 RVA: 0x0051E6A2 File Offset: 0x0051C8A2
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

		// Token: 0x06001DF0 RID: 7664 RVA: 0x00003B7A File Offset: 0x00001D7A
		private ItemTooltip()
		{
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x0051E6BC File Offset: 0x0051C8BC
		private ItemTooltip(string key)
		{
			this._text = Language.GetText(key);
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x0051E6D0 File Offset: 0x0051C8D0
		public static ItemTooltip FromLanguageKey(string key)
		{
			return new ItemTooltip(key);
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x0051E6D8 File Offset: 0x0051C8D8
		public string GetLine(int line)
		{
			this.ValidateTooltip();
			return this._tooltipLines[line];
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x0051E6E8 File Offset: 0x0051C8E8
		private ItemTooltip(string[] hardcodedLines)
		{
			this._validatorKey = ItemTooltip._neverUpdateHack;
			this._tooltipLines = hardcodedLines;
			this._processedText = string.Join("\n", hardcodedLines);
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x0051E713 File Offset: 0x0051C913
		public static ItemTooltip FromHardcodedText(params string[] text)
		{
			return new ItemTooltip(text);
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x0051E71C File Offset: 0x0051C91C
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

		// Token: 0x06001DF7 RID: 7671 RVA: 0x0051E7A1 File Offset: 0x0051C9A1
		public static void InvalidateTooltips()
		{
			ItemTooltip._globalValidatorKey += 1UL;
			if (ItemTooltip._globalValidatorKey == 18446744073709551615UL)
			{
				ItemTooltip._globalValidatorKey = 0UL;
			}
		}

		// Token: 0x04001872 RID: 6258
		public static readonly ItemTooltip None = new ItemTooltip();

		// Token: 0x04001873 RID: 6259
		private static ulong _globalValidatorKey = 1UL;

		// Token: 0x04001874 RID: 6260
		private static readonly ulong _neverUpdateHack = ulong.MaxValue;

		// Token: 0x04001875 RID: 6261
		private string[] _tooltipLines;

		// Token: 0x04001876 RID: 6262
		private ulong _validatorKey;

		// Token: 0x04001877 RID: 6263
		private readonly LocalizedText _text;

		// Token: 0x04001878 RID: 6264
		private string _processedText;
	}
}
