using System;
using System.Threading;
using rail;
using Terraria.Social.Base;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002BE RID: 702
	public class AchievementsSocialModule : AchievementsSocialModule
	{
		// Token: 0x06002229 RID: 8745 RVA: 0x0052D508 File Offset: 0x0052B708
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

		// Token: 0x0600222A RID: 8746 RVA: 0x0052D597 File Offset: 0x0052B797
		public override void Shutdown()
		{
			this.StoreStats();
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x0052D5A0 File Offset: 0x0052B7A0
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

		// Token: 0x0600222C RID: 8748 RVA: 0x0052D5E4 File Offset: 0x0052B7E4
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

		// Token: 0x0600222D RID: 8749 RVA: 0x0052D628 File Offset: 0x0052B828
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

		// Token: 0x0600222E RID: 8750 RVA: 0x0052D64C File Offset: 0x0052B84C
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

		// Token: 0x0600222F RID: 8751 RVA: 0x0052D67C File Offset: 0x0052B87C
		public override byte[] GetEncryptionKey()
		{
			RailComparableID railID = rail_api.RailFactory().RailPlayer().GetRailID();
			byte[] array = new byte[16];
			byte[] bytes = BitConverter.GetBytes(railID.id_);
			Array.Copy(bytes, array, 8);
			Array.Copy(bytes, 0, array, 8, 8);
			return array;
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x0052D6BC File Offset: 0x0052B8BC
		public override string GetSavePath()
		{
			return "/achievements-wegame.dat";
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x0052D6C4 File Offset: 0x0052B8C4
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

		// Token: 0x06002232 RID: 8754 RVA: 0x0052D6E8 File Offset: 0x0052B8E8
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

		// Token: 0x06002233 RID: 8755 RVA: 0x0052D718 File Offset: 0x0052B918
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

		// Token: 0x06002234 RID: 8756 RVA: 0x0052D740 File Offset: 0x0052B940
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

		// Token: 0x06002235 RID: 8757 RVA: 0x0052D774 File Offset: 0x0052B974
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

		// Token: 0x06002236 RID: 8758 RVA: 0x0052D79C File Offset: 0x0052B99C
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

		// Token: 0x06002237 RID: 8759 RVA: 0x0052D7D7 File Offset: 0x0052B9D7
		public override void StoreStats()
		{
			this.SaveStats();
			this.SaveAchievement();
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x0052D7E8 File Offset: 0x0052B9E8
		private void SaveStats()
		{
			IRailPlayerStats myPlayerStats = this.GetMyPlayerStats();
			if (myPlayerStats != null)
			{
				myPlayerStats.AsyncStoreStats("");
			}
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x0052D80C File Offset: 0x0052BA0C
		private void SaveAchievement()
		{
			IRailPlayerAchievement myPlayerAchievement = this.GetMyPlayerAchievement();
			if (myPlayerAchievement != null)
			{
				myPlayerAchievement.AsyncStoreAchievement("");
			}
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x0052D830 File Offset: 0x0052BA30
		public override void CompleteAchievement(string name)
		{
			IRailPlayerAchievement myPlayerAchievement = this.GetMyPlayerAchievement();
			if (myPlayerAchievement != null)
			{
				myPlayerAchievement.MakeAchievement(name);
			}
		}

		// Token: 0x04001C99 RID: 7321
		private const string FILE_NAME = "/achievements-wegame.dat";

		// Token: 0x04001C9A RID: 7322
		private bool _areStatsReceived;

		// Token: 0x04001C9B RID: 7323
		private bool _areAchievementReceived;

		// Token: 0x04001C9C RID: 7324
		private RailCallBackHelper _callbackHelper = new RailCallBackHelper();

		// Token: 0x04001C9D RID: 7325
		private IRailPlayerAchievement _playerAchievement;

		// Token: 0x04001C9E RID: 7326
		private IRailPlayerStats _playerStats;
	}
}
