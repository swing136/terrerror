using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.IO;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006C9 RID: 1737
	public class BigProgressBarSystem
	{
		// Token: 0x06003C79 RID: 15481 RVA: 0x00620F74 File Offset: 0x0061F174
		public void BindTo(Preferences preferences)
		{
			preferences.OnLoad += this.Configuration_OnLoad;
			preferences.OnSave += this.Configuration_Save;
		}

		// Token: 0x06003C7A RID: 15482 RVA: 0x00620F9A File Offset: 0x0061F19A
		public void Update()
		{
			if (this._currentBar == null)
			{
				this.TryFindingNPCToTrack();
			}
			if (this._currentBar == null)
			{
				return;
			}
			if (!this._currentBar.ValidateAndCollectNecessaryInfo(ref this._info))
			{
				this._currentBar = null;
			}
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x00620FCD File Offset: 0x0061F1CD
		public void Draw(SpriteBatch spriteBatch)
		{
			if (this._currentBar == null)
			{
				return;
			}
			this._currentBar.Draw(ref this._info, spriteBatch);
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x00620FEC File Offset: 0x0061F1EC
		private void TryFindingNPCToTrack()
		{
			Rectangle value = new Rectangle((int)Main.screenPosition.X, (int)Main.screenPosition.Y, Main.screenWidth, Main.screenHeight);
			value.Inflate(5000, 5000);
			float num = float.PositiveInfinity;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active && npc.Hitbox.Intersects(value))
				{
					float num2 = npc.Distance(Main.LocalPlayer.Center);
					if (num > num2 && this.TryTracking(i))
					{
						num = num2;
					}
				}
			}
		}

		// Token: 0x06003C7D RID: 15485 RVA: 0x0062108C File Offset: 0x0061F28C
		public bool TryTracking(int npcIndex)
		{
			if (npcIndex < 0 || npcIndex > Main.maxNPCs)
			{
				return false;
			}
			NPC npc = Main.npc[npcIndex];
			if (!npc.active)
			{
				return false;
			}
			BigProgressBarInfo info = new BigProgressBarInfo
			{
				npcIndexToAimAt = npcIndex
			};
			IBigProgressBar bigProgressBar = this._bossBar;
			IBigProgressBar bigProgressBar2;
			if (this._bossBarsByNpcNetId.TryGetValue(npc.netID, out bigProgressBar2))
			{
				bigProgressBar = bigProgressBar2;
			}
			if (!bigProgressBar.ValidateAndCollectNecessaryInfo(ref info))
			{
				return false;
			}
			this._currentBar = bigProgressBar;
			info.showText = true;
			this._info = info;
			return true;
		}

		// Token: 0x06003C7E RID: 15486 RVA: 0x0062110D File Offset: 0x0061F30D
		private void Configuration_Save(Preferences obj)
		{
			obj.Put("ShowBossBarHealthText", BigProgressBarSystem.ShowText);
		}

		// Token: 0x06003C7F RID: 15487 RVA: 0x00621124 File Offset: 0x0061F324
		private void Configuration_OnLoad(Preferences obj)
		{
			BigProgressBarSystem.ShowText = obj.Get<bool>("ShowBossBarHealthText", BigProgressBarSystem.ShowText);
		}

		// Token: 0x06003C80 RID: 15488 RVA: 0x0062113B File Offset: 0x0061F33B
		public static void ToggleShowText()
		{
			BigProgressBarSystem.ShowText = !BigProgressBarSystem.ShowText;
		}

		// Token: 0x04006AE2 RID: 27362
		private IBigProgressBar _currentBar;

		// Token: 0x04006AE3 RID: 27363
		private CommonBossBigProgressBar _bossBar = new CommonBossBigProgressBar();

		// Token: 0x04006AE4 RID: 27364
		private BigProgressBarInfo _info;

		// Token: 0x04006AE5 RID: 27365
		private static TwinsBigProgressBar _twinsBar = new TwinsBigProgressBar();

		// Token: 0x04006AE6 RID: 27366
		private static EaterOfWorldsProgressBar _eaterOfWorldsBar = new EaterOfWorldsProgressBar();

		// Token: 0x04006AE7 RID: 27367
		private static BrainOfCthuluBigProgressBar _brainOfCthuluBar = new BrainOfCthuluBigProgressBar();

		// Token: 0x04006AE8 RID: 27368
		private static GolemHeadProgressBar _golemBar = new GolemHeadProgressBar();

		// Token: 0x04006AE9 RID: 27369
		private static MoonLordProgressBar _moonlordBar = new MoonLordProgressBar();

		// Token: 0x04006AEA RID: 27370
		private static SolarFlarePillarBigProgressBar _solarPillarBar = new SolarFlarePillarBigProgressBar();

		// Token: 0x04006AEB RID: 27371
		private static VortexPillarBigProgressBar _vortexPillarBar = new VortexPillarBigProgressBar();

		// Token: 0x04006AEC RID: 27372
		private static NebulaPillarBigProgressBar _nebulaPillarBar = new NebulaPillarBigProgressBar();

		// Token: 0x04006AED RID: 27373
		private static StardustPillarBigProgressBar _stardustPillarBar = new StardustPillarBigProgressBar();

		// Token: 0x04006AEE RID: 27374
		private static NeverValidProgressBar _neverValid = new NeverValidProgressBar();

		// Token: 0x04006AEF RID: 27375
		private static PirateShipBigProgressBar _pirateShipBar = new PirateShipBigProgressBar();

		// Token: 0x04006AF0 RID: 27376
		private static MartianSaucerBigProgressBar _martianSaucerBar = new MartianSaucerBigProgressBar();

		// Token: 0x04006AF1 RID: 27377
		private static DeerclopsBigProgressBar _deerclopsBar = new DeerclopsBigProgressBar();

		// Token: 0x04006AF2 RID: 27378
		public static bool ShowText = true;

		// Token: 0x04006AF3 RID: 27379
		private Dictionary<int, IBigProgressBar> _bossBarsByNpcNetId = new Dictionary<int, IBigProgressBar>
		{
			{
				125,
				BigProgressBarSystem._twinsBar
			},
			{
				126,
				BigProgressBarSystem._twinsBar
			},
			{
				13,
				BigProgressBarSystem._eaterOfWorldsBar
			},
			{
				14,
				BigProgressBarSystem._eaterOfWorldsBar
			},
			{
				15,
				BigProgressBarSystem._eaterOfWorldsBar
			},
			{
				266,
				BigProgressBarSystem._brainOfCthuluBar
			},
			{
				245,
				BigProgressBarSystem._golemBar
			},
			{
				246,
				BigProgressBarSystem._golemBar
			},
			{
				249,
				BigProgressBarSystem._neverValid
			},
			{
				517,
				BigProgressBarSystem._solarPillarBar
			},
			{
				422,
				BigProgressBarSystem._vortexPillarBar
			},
			{
				507,
				BigProgressBarSystem._nebulaPillarBar
			},
			{
				493,
				BigProgressBarSystem._stardustPillarBar
			},
			{
				398,
				BigProgressBarSystem._moonlordBar
			},
			{
				396,
				BigProgressBarSystem._moonlordBar
			},
			{
				397,
				BigProgressBarSystem._moonlordBar
			},
			{
				548,
				BigProgressBarSystem._neverValid
			},
			{
				549,
				BigProgressBarSystem._neverValid
			},
			{
				491,
				BigProgressBarSystem._pirateShipBar
			},
			{
				492,
				BigProgressBarSystem._pirateShipBar
			},
			{
				440,
				BigProgressBarSystem._neverValid
			},
			{
				395,
				BigProgressBarSystem._martianSaucerBar
			},
			{
				393,
				BigProgressBarSystem._martianSaucerBar
			},
			{
				394,
				BigProgressBarSystem._martianSaucerBar
			},
			{
				68,
				BigProgressBarSystem._neverValid
			},
			{
				668,
				BigProgressBarSystem._deerclopsBar
			}
		};

		// Token: 0x04006AF4 RID: 27380
		private const string _preferencesKey = "ShowBossBarHealthText";
	}
}
