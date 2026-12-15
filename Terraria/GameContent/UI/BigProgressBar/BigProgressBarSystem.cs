using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.IO;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007A7 RID: 1959
	public class BigProgressBarSystem
	{
		// Token: 0x06003C26 RID: 15398 RVA: 0x00609F18 File Offset: 0x00608118
		public void BindTo(Preferences preferences)
		{
			preferences.OnLoad += this.Configuration_OnLoad;
			preferences.OnSave += this.Configuration_Save;
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x00609F3E File Offset: 0x0060813E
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

		// Token: 0x06003C28 RID: 15400 RVA: 0x00609F71 File Offset: 0x00608171
		public void Draw(SpriteBatch spriteBatch)
		{
			if (this._currentBar == null)
			{
				return;
			}
			this._currentBar.Draw(ref this._info, spriteBatch);
		}

		// Token: 0x06003C29 RID: 15401 RVA: 0x00609F90 File Offset: 0x00608190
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

		// Token: 0x06003C2A RID: 15402 RVA: 0x0060A030 File Offset: 0x00608230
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

		// Token: 0x06003C2B RID: 15403 RVA: 0x0060A0B1 File Offset: 0x006082B1
		private void Configuration_Save(Preferences obj)
		{
			obj.Put("ShowBossBarHealthText", BigProgressBarSystem.ShowText);
		}

		// Token: 0x06003C2C RID: 15404 RVA: 0x0060A0C8 File Offset: 0x006082C8
		private void Configuration_OnLoad(Preferences obj)
		{
			BigProgressBarSystem.ShowText = obj.Get<bool>("ShowBossBarHealthText", BigProgressBarSystem.ShowText);
		}

		// Token: 0x06003C2D RID: 15405 RVA: 0x0060A0DF File Offset: 0x006082DF
		public static void ToggleShowText()
		{
			BigProgressBarSystem.ShowText = !BigProgressBarSystem.ShowText;
		}

		// Token: 0x040068E7 RID: 26855
		private IBigProgressBar _currentBar;

		// Token: 0x040068E8 RID: 26856
		private CommonBossBigProgressBar _bossBar = new CommonBossBigProgressBar();

		// Token: 0x040068E9 RID: 26857
		private BigProgressBarInfo _info;

		// Token: 0x040068EA RID: 26858
		private static TwinsBigProgressBar _twinsBar = new TwinsBigProgressBar();

		// Token: 0x040068EB RID: 26859
		private static EaterOfWorldsProgressBar _eaterOfWorldsBar = new EaterOfWorldsProgressBar();

		// Token: 0x040068EC RID: 26860
		private static BrainOfCthuluBigProgressBar _brainOfCthuluBar = new BrainOfCthuluBigProgressBar();

		// Token: 0x040068ED RID: 26861
		private static GolemHeadProgressBar _golemBar = new GolemHeadProgressBar();

		// Token: 0x040068EE RID: 26862
		private static MoonLordProgressBar _moonlordBar = new MoonLordProgressBar();

		// Token: 0x040068EF RID: 26863
		private static SolarFlarePillarBigProgressBar _solarPillarBar = new SolarFlarePillarBigProgressBar();

		// Token: 0x040068F0 RID: 26864
		private static VortexPillarBigProgressBar _vortexPillarBar = new VortexPillarBigProgressBar();

		// Token: 0x040068F1 RID: 26865
		private static NebulaPillarBigProgressBar _nebulaPillarBar = new NebulaPillarBigProgressBar();

		// Token: 0x040068F2 RID: 26866
		private static StardustPillarBigProgressBar _stardustPillarBar = new StardustPillarBigProgressBar();

		// Token: 0x040068F3 RID: 26867
		private static NeverValidProgressBar _neverValid = new NeverValidProgressBar();

		// Token: 0x040068F4 RID: 26868
		private static PirateShipBigProgressBar _pirateShipBar = new PirateShipBigProgressBar();

		// Token: 0x040068F5 RID: 26869
		private static MartianSaucerBigProgressBar _martianSaucerBar = new MartianSaucerBigProgressBar();

		// Token: 0x040068F6 RID: 26870
		private static DeerclopsBigProgressBar _deerclopsBar = new DeerclopsBigProgressBar();

		// Token: 0x040068F7 RID: 26871
		public static bool ShowText = true;

		// Token: 0x040068F8 RID: 26872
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

		// Token: 0x040068F9 RID: 26873
		private const string _preferencesKey = "ShowBossBarHealthText";
	}
}
