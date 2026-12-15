using System;
using System.Text.RegularExpressions;
using Terraria.Utilities;

namespace Terraria.Localization
{
	// Token: 0x020003AB RID: 939
	public static class Language
	{
		// Token: 0x17000395 RID: 917
		// (get) Token: 0x060029B4 RID: 10676 RVA: 0x0056BFCF File Offset: 0x0056A1CF
		public static GameCulture ActiveCulture
		{
			get
			{
				return LanguageManager.Instance.ActiveCulture;
			}
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x0056BFDB File Offset: 0x0056A1DB
		public static LocalizedText GetText(string key)
		{
			return LanguageManager.Instance.GetText(key);
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x0056BFE8 File Offset: 0x0056A1E8
		public static string GetTextValue(string key)
		{
			return LanguageManager.Instance.GetTextValue(key);
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x0056BFF5 File Offset: 0x0056A1F5
		public static string GetTextValue(string key, object arg0)
		{
			return LanguageManager.Instance.GetTextValue(key, arg0);
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x0056C003 File Offset: 0x0056A203
		public static string GetTextValue(string key, object arg0, object arg1)
		{
			return LanguageManager.Instance.GetTextValue(key, arg0, arg1);
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x0056C012 File Offset: 0x0056A212
		public static string GetTextValue(string key, object arg0, object arg1, object arg2)
		{
			return LanguageManager.Instance.GetTextValue(key, arg0, arg1, arg2);
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x0056C022 File Offset: 0x0056A222
		public static string GetTextValue(string key, params object[] args)
		{
			return LanguageManager.Instance.GetTextValue(key, args);
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x0056C030 File Offset: 0x0056A230
		public static string GetTextValueWith(string key, object obj)
		{
			return LanguageManager.Instance.GetText(key).FormatWith(obj);
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x0056C043 File Offset: 0x0056A243
		public static bool Exists(string key)
		{
			return LanguageManager.Instance.Exists(key);
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x0056C050 File Offset: 0x0056A250
		public static int GetCategorySize(string key)
		{
			return LanguageManager.Instance.GetCategorySize(key);
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x0056C05D File Offset: 0x0056A25D
		public static LocalizedText[] FindAll(Regex regex)
		{
			return LanguageManager.Instance.FindAll(regex);
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x0056C06A File Offset: 0x0056A26A
		public static LocalizedText[] FindAll(LanguageSearchFilter filter)
		{
			return LanguageManager.Instance.FindAll(filter);
		}

		// Token: 0x060029C0 RID: 10688 RVA: 0x0056C077 File Offset: 0x0056A277
		public static LocalizedText SelectRandom(LanguageSearchFilter filter, UnifiedRandom random = null)
		{
			return LanguageManager.Instance.SelectRandom(filter, random);
		}

		// Token: 0x060029C1 RID: 10689 RVA: 0x0056C085 File Offset: 0x0056A285
		public static LocalizedText RandomFromCategory(string categoryName, UnifiedRandom random = null)
		{
			return LanguageManager.Instance.RandomFromCategory(categoryName, random);
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x0056C093 File Offset: 0x0056A293
		public static bool TryGetVariation(string key, string variant, out string value)
		{
			return LanguageManager.Instance.TryGetVariation(key, variant, out value);
		}
	}
}
