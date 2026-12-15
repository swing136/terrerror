using System;
using System.Text.RegularExpressions;
using Terraria.Utilities;

namespace Terraria.Localization
{
	// Token: 0x02000327 RID: 807
	public static class Language
	{
		// Token: 0x170002FF RID: 767
		// (get) Token: 0x0600250D RID: 9485 RVA: 0x005353D3 File Offset: 0x005335D3
		public static GameCulture ActiveCulture
		{
			get
			{
				return LanguageManager.Instance.ActiveCulture;
			}
		}

		// Token: 0x0600250E RID: 9486 RVA: 0x005353DF File Offset: 0x005335DF
		public static LocalizedText GetText(string key)
		{
			return LanguageManager.Instance.GetText(key);
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x005353EC File Offset: 0x005335EC
		public static string GetTextValue(string key)
		{
			return LanguageManager.Instance.GetTextValue(key);
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x005353F9 File Offset: 0x005335F9
		public static string GetTextValue(string key, object arg0)
		{
			return LanguageManager.Instance.GetTextValue(key, arg0);
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x00535407 File Offset: 0x00533607
		public static string GetTextValue(string key, object arg0, object arg1)
		{
			return LanguageManager.Instance.GetTextValue(key, arg0, arg1);
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x00535416 File Offset: 0x00533616
		public static string GetTextValue(string key, object arg0, object arg1, object arg2)
		{
			return LanguageManager.Instance.GetTextValue(key, arg0, arg1, arg2);
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x00535426 File Offset: 0x00533626
		public static string GetTextValue(string key, params object[] args)
		{
			return LanguageManager.Instance.GetTextValue(key, args);
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x00535434 File Offset: 0x00533634
		public static string GetTextValueWith(string key, object obj)
		{
			return LanguageManager.Instance.GetText(key).FormatWith(obj);
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x00535447 File Offset: 0x00533647
		public static bool Exists(string key)
		{
			return LanguageManager.Instance.Exists(key);
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x00535454 File Offset: 0x00533654
		public static int GetCategorySize(string key)
		{
			return LanguageManager.Instance.GetCategorySize(key);
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x00535461 File Offset: 0x00533661
		public static LocalizedText[] FindAll(Regex regex)
		{
			return LanguageManager.Instance.FindAll(regex);
		}

		// Token: 0x06002518 RID: 9496 RVA: 0x0053546E File Offset: 0x0053366E
		public static LocalizedText[] FindAll(LanguageSearchFilter filter)
		{
			return LanguageManager.Instance.FindAll(filter);
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x0053547B File Offset: 0x0053367B
		public static LocalizedText SelectRandom(LanguageSearchFilter filter, UnifiedRandom random = null)
		{
			return LanguageManager.Instance.SelectRandom(filter, random);
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x00535489 File Offset: 0x00533689
		public static LocalizedText RandomFromCategory(string categoryName, UnifiedRandom random = null)
		{
			return LanguageManager.Instance.RandomFromCategory(categoryName, random);
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x00535497 File Offset: 0x00533697
		public static bool TryGetVariation(string key, string variant, out string value)
		{
			return LanguageManager.Instance.TryGetVariation(key, variant, out value);
		}
	}
}
