using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Terraria.Localization
{
	// Token: 0x02000322 RID: 802
	public class GameCulture
	{
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x005351C9 File Offset: 0x005333C9
		// (set) Token: 0x060024FA RID: 9466 RVA: 0x005351D0 File Offset: 0x005333D0
		public static GameCulture DefaultCulture { get; set; } = GameCulture._NamedCultures[GameCulture.CultureName.English];

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x005351D8 File Offset: 0x005333D8
		public bool IsActive
		{
			get
			{
				return Language.ActiveCulture == this;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060024FC RID: 9468 RVA: 0x005351E2 File Offset: 0x005333E2
		public string Name
		{
			get
			{
				return this.CultureInfo.Name;
			}
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x005351EF File Offset: 0x005333EF
		public static GameCulture FromCultureName(GameCulture.CultureName name)
		{
			if (!GameCulture._NamedCultures.ContainsKey(name))
			{
				return GameCulture.DefaultCulture;
			}
			return GameCulture._NamedCultures[name];
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x0053520F File Offset: 0x0053340F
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

		// Token: 0x060024FF RID: 9471 RVA: 0x00535238 File Offset: 0x00533438
		public static GameCulture FromName(string name)
		{
			return GameCulture._legacyCultures.Values.SingleOrDefault((GameCulture culture) => culture.Name == name) ?? GameCulture.DefaultCulture;
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x0053537F File Offset: 0x0053357F
		public GameCulture(string name, int legacyId)
		{
			this.CultureInfo = new CultureInfo(name);
			this.LegacyId = legacyId;
			GameCulture.RegisterLegacyCulture(this, legacyId);
		}

		// Token: 0x06002502 RID: 9474 RVA: 0x005353A1 File Offset: 0x005335A1
		private static void RegisterLegacyCulture(GameCulture culture, int legacyId)
		{
			if (GameCulture._legacyCultures == null)
			{
				GameCulture._legacyCultures = new Dictionary<int, GameCulture>();
			}
			GameCulture._legacyCultures.Add(legacyId, culture);
		}

		// Token: 0x04001DC1 RID: 7617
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

		// Token: 0x04001DC3 RID: 7619
		private static Dictionary<int, GameCulture> _legacyCultures;

		// Token: 0x04001DC4 RID: 7620
		public readonly CultureInfo CultureInfo;

		// Token: 0x04001DC5 RID: 7621
		public readonly int LegacyId;

		// Token: 0x02000323 RID: 803
		public enum CultureName
		{
			// Token: 0x04001DC7 RID: 7623
			English = 1,
			// Token: 0x04001DC8 RID: 7624
			German,
			// Token: 0x04001DC9 RID: 7625
			Italian,
			// Token: 0x04001DCA RID: 7626
			French,
			// Token: 0x04001DCB RID: 7627
			Spanish,
			// Token: 0x04001DCC RID: 7628
			Russian,
			// Token: 0x04001DCD RID: 7629
			Chinese,
			// Token: 0x04001DCE RID: 7630
			Portuguese,
			// Token: 0x04001DCF RID: 7631
			Polish,
			// Token: 0x04001DD0 RID: 7632
			Japanese,
			// Token: 0x04001DD1 RID: 7633
			Korean,
			// Token: 0x04001DD2 RID: 7634
			ChineseTraditional,
			// Token: 0x04001DD3 RID: 7635
			Unknown = 9999
		}
	}
}
