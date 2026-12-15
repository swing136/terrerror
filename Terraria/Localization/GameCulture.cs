using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Terraria.Localization
{
	// Token: 0x020003A6 RID: 934
	public class GameCulture
	{
		// Token: 0x17000392 RID: 914
		// (get) Token: 0x060029A0 RID: 10656 RVA: 0x0056BDC4 File Offset: 0x00569FC4
		// (set) Token: 0x060029A1 RID: 10657 RVA: 0x0056BDCB File Offset: 0x00569FCB
		public static GameCulture DefaultCulture { get; set; } = GameCulture._NamedCultures[GameCulture.CultureName.English];

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x060029A2 RID: 10658 RVA: 0x0056BDD3 File Offset: 0x00569FD3
		public bool IsActive
		{
			get
			{
				return Language.ActiveCulture == this;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x060029A3 RID: 10659 RVA: 0x0056BDDD File Offset: 0x00569FDD
		public string Name
		{
			get
			{
				return this.CultureInfo.Name;
			}
		}

		// Token: 0x060029A4 RID: 10660 RVA: 0x0056BDEA File Offset: 0x00569FEA
		public static GameCulture FromCultureName(GameCulture.CultureName name)
		{
			if (!GameCulture._NamedCultures.ContainsKey(name))
			{
				return GameCulture.DefaultCulture;
			}
			return GameCulture._NamedCultures[name];
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x0056BE0A File Offset: 0x0056A00A
		public static GameCulture FromLegacyId(int id)
		{
			if (id < 1)
			{
				id = 1;
			}
			if (!GameCulture._legacyCultures.ContainsKey(id))
			{
				return GameCulture.DefaultCulture;
			}
			return GameCulture._legacyCultures[id];
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x0056BE34 File Offset: 0x0056A034
		public static GameCulture FromName(string name)
		{
			return GameCulture._legacyCultures.Values.SingleOrDefault((GameCulture culture) => culture.Name == name) ?? GameCulture.DefaultCulture;
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x0056BF7B File Offset: 0x0056A17B
		public GameCulture(string name, int legacyId)
		{
			this.CultureInfo = new CultureInfo(name);
			this.LegacyId = legacyId;
			GameCulture.RegisterLegacyCulture(this, legacyId);
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x0056BF9D File Offset: 0x0056A19D
		private static void RegisterLegacyCulture(GameCulture culture, int legacyId)
		{
			if (GameCulture._legacyCultures == null)
			{
				GameCulture._legacyCultures = new Dictionary<int, GameCulture>();
			}
			GameCulture._legacyCultures.Add(legacyId, culture);
		}

		// Token: 0x040020EC RID: 8428
		private static Dictionary<GameCulture.CultureName, GameCulture> _NamedCultures = new Dictionary<GameCulture.CultureName, GameCulture>
		{
			{
				GameCulture.CultureName.English,
				new GameCulture("en-US", 1)
			},
			{
				GameCulture.CultureName.German,
				new GameCulture("de-DE", 2)
			},
			{
				GameCulture.CultureName.Italian,
				new GameCulture("it-IT", 3)
			},
			{
				GameCulture.CultureName.French,
				new GameCulture("fr-FR", 4)
			},
			{
				GameCulture.CultureName.Spanish,
				new GameCulture("es-ES", 5)
			},
			{
				GameCulture.CultureName.Russian,
				new GameCulture("ru-RU", 6)
			},
			{
				GameCulture.CultureName.Chinese,
				new GameCulture("zh-Hans", 7)
			},
			{
				GameCulture.CultureName.Portuguese,
				new GameCulture("pt-BR", 8)
			},
			{
				GameCulture.CultureName.Polish,
				new GameCulture("pl-PL", 9)
			},
			{
				GameCulture.CultureName.Japanese,
				new GameCulture("ja-JP", 10)
			},
			{
				GameCulture.CultureName.Korean,
				new GameCulture("ko-KR", 11)
			},
			{
				GameCulture.CultureName.ChineseTraditional,
				new GameCulture("zh-Hant", 12)
			}
		};

		// Token: 0x040020EE RID: 8430
		private static Dictionary<int, GameCulture> _legacyCultures;

		// Token: 0x040020EF RID: 8431
		public readonly CultureInfo CultureInfo;

		// Token: 0x040020F0 RID: 8432
		public readonly int LegacyId;

		// Token: 0x020003A7 RID: 935
		public enum CultureName
		{
			// Token: 0x040020F2 RID: 8434
			English = 1,
			// Token: 0x040020F3 RID: 8435
			German,
			// Token: 0x040020F4 RID: 8436
			Italian,
			// Token: 0x040020F5 RID: 8437
			French,
			// Token: 0x040020F6 RID: 8438
			Spanish,
			// Token: 0x040020F7 RID: 8439
			Russian,
			// Token: 0x040020F8 RID: 8440
			Chinese,
			// Token: 0x040020F9 RID: 8441
			Portuguese,
			// Token: 0x040020FA RID: 8442
			Polish,
			// Token: 0x040020FB RID: 8443
			Japanese,
			// Token: 0x040020FC RID: 8444
			Korean,
			// Token: 0x040020FD RID: 8445
			ChineseTraditional,
			// Token: 0x040020FE RID: 8446
			Unknown = 9999
		}
	}
}
