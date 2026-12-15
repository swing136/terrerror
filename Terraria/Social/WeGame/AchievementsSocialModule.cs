using System;
using System.Threading;
using rail;
using Terraria.Social.Base;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000312 RID: 786
	public class AchievementsSocialModule : AchievementsSocialModule
	{
		// Token: 0x060025E8 RID: 9704 RVA: 0x00554E78 File Offset: 0x00553078
		public override void Initialize()
		{
			this._callbackHelper.RegisterCallback(2001, new RailEventCallBackHandler(this.RailEventCallBack));
			this._callbackHelper.RegisterCallback(2101, new RailEventCallBackHandler(this.RailEventCallBack));
			IRailPlayerStats myPlayerStats = this.GetMyPlayerStats();
			IRailPlayerAchievement myPlayerAchievement = this.GetMyPlayerAchievement();
			if (myPlayerStats != null && myPlayerAchievement != null)
			{
				myPlayerStats.AsyncRequestStats("");
				myPlayerAchievement.AsyncRequestAchievement("");
				while (!this._areStatsReceived && !this._areAchievementReceived)
				{
					CoreSocialModule.RailEventTick();
					Thread.Sleep(10);
				}
			}
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x00554F07 File Offset: 0x00553107
		public override void Shutdown()
		{
			this.StoreStats();
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x00554F10 File Offset: 0x00553110
		private IRailPlayerStats GetMyPlayerStats()
		{
			if (this._playerStats == null)
			{
				IRailStatisticHelper railStatisticHelper = rail_api.RailFactory().RailStatisticHelper();
				if (railStatisticHelper != null)
				{
					this._playerStats = railStatisticHelper.CreatePlayerStats(new RailID
					{
						id_ = 0UL
					});
				}
			}
			return this._playerStats;
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x00554F54 File Offset: 0x00553154
		private IRailPlayerAchievement GetMyPlayerAchievement()
		{
			if (this._playerAchievement == null)
			{
				IRailAchievementHelper railAchievementHelper = rail_api.RailFactory().RailAchievementHelper();
				if (railAchievementHelper != null)
				{
					this._playerAchievement = railAchievementHelper.CreatePlayerAchievement(new RailID
					{
						id_ = 0UL
					});
				}
			}
			return this._playerAchievement;
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x00554F98 File Offset: 0x00553198
		public void RailEventCallBack(RAILEventID eventId, EventBase data)
		{
			if (eventId == 2001)
			{
				this._areStatsReceived = true;
				return;
			}
			if (eventId != 2101)
			{
				return;
			}
			this._areAchievementReceived = true;
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x00554FBC File Offset: 0x005531BC
		public override bool IsAchievementCompleted(string name)
		{
			bool flag = false;
			RailResult railResult = 1;
			IRailPlayerAchievement myPlayerAchievement = this.GetMyPlayerAchievement();
			if (myPlayerAchievement != null)
			{
				railResult = myPlayerAchievement.HasAchieved(name, ref flag);
			}
			return flag && railResult == 0;
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x00554FEC File Offset: 0x005531EC
		public override byte[] GetEncryptionKey()
		{
			RailComparableID railID = rail_api.RailFactory().RailPlayer().GetRailID();
			byte[] array = new byte[16];
			byte[] bytes = BitConverter.GetBytes(railID.id_);
			Array.Copy(bytes, array, 8);
			Array.Copy(bytes, 0, array, 8, 8);
			return array;
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x0055502C File Offset: 0x0055322C
		public override string GetSavePath()
		{
			return "/achievements-wegame.dat";
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x00555034 File Offset: 0x00553234
		private int GetIntStat(string name)
		{
			int result = 0;
			IRailPlayerStats myPlayerStats = this.GetMyPlayerStats();
			if (myPlayerStats != null)
			{
				myPlayerStats.GetStatValue(name, ref result);
			}
			return result;
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x00555058 File Offset: 0x00553258
		private float GetFloatStat(string name)
		{
			double num = 0.0;
			IRailPlayerStats myPlayerStats = this.GetMyPlayerStats();
			if (myPlayerStats != null)
			{
				myPlayerStats.GetStatValue(name, ref num);
			}
			return (float)num;
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x00555088 File Offset: 0x00553288
		private bool SetFloatStat(string name, float value)
		{
			IRailPlayerStats myPlayerStats = this.GetMyPlayerStats();
			RailResult railResult = 1;
			if (myPlayerStats != null)
			{
				railResult = myPlayerStats.SetStatValue(name, (double)value);
			}
			return railResult == 0;
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x005550B0 File Offset: 0x005532B0
		public override void UpdateIntStat(string name, int value)
		{
			IRailPlayerStats myPlayerStats = this.GetMyPlayerStats();
			if (myPlayerStats != null)
			{
				int num = 0;
				if (myPlayerStats.GetStatValue(name, ref num) == null && num < value)
				{
					myPlayerStats.SetStatValue(name, value);
				}
			}
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x005550E4 File Offset: 0x005532E4
		private bool SetIntStat(string name, int value)
		{
			IRailPlayerStats myPlayerStats = this.GetMyPlayerStats();
			RailResult railResult = 1;
			if (myPlayerStats != null)
			{
				railResult = myPlayerStats.SetStatValue(name, value);
			}
			return railResult == 0;
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x0055510C File Offset: 0x0055330C
		public override void UpdateFloatStat(string name, float value)
		{
			IRailPlayerStats myPlayerStats = this.GetMyPlayerStats();
			if (myPlayerStats != null)
			{
				double num = 0.0;
				if (myPlayerStats.GetStatValue(name, ref num) == null && (float)num < value)
				{
					myPlayerStats.SetStatValue(name, (double)value);
				}
			}
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x00555147 File Offset: 0x00553347
		public override void StoreStats()
		{
			this.SaveStats();
			this.SaveAchievement();
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x00555158 File Offset: 0x00553358
		private void SaveStats()
		{
			IRailPlayerStats myPlayerStats = this.GetMyPlayerStats();
			if (myPlayerStats != null)
			{
				myPlayerStats.AsyncStoreStats("");
			}
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x0055517C File Offset: 0x0055337C
		private void SaveAchievement()
		{
			IRailPlayerAchievement myPlayerAchievement = this.GetMyPlayerAchievement();
			if (myPlayerAchievement != null)
			{
				myPlayerAchievement.AsyncStoreAchievement("");
			}
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x005551A0 File Offset: 0x005533A0
		public override void CompleteAchievement(string name)
		{
			IRailPlayerAchievement myPlayerAchievement = this.GetMyPlayerAchievement();
			if (myPlayerAchievement != null)
			{
				myPlayerAchievement.MakeAchievement(name);
			}
		}

		// Token: 0x04001F0D RID: 7949
		private const string FILE_NAME = "/achievements-wegame.dat";

		// Token: 0x04001F0E RID: 7950
		private bool _areStatsReceived;

		// Token: 0x04001F0F RID: 7951
		private bool _areAchievementReceived;

		// Token: 0x04001F10 RID: 7952
		private RailCallBackHelper _callbackHelper = new RailCallBackHelper();

		// Token: 0x04001F11 RID: 7953
		private IRailPlayerAchievement _playerAchievement;

		// Token: 0x04001F12 RID: 7954
		private IRailPlayerStats _playerStats;
	}
}
