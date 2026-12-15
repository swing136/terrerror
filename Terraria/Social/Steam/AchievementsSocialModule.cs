using System;
using System.Collections.Generic;
using System.Threading;
using Steamworks;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x02000346 RID: 838
	public class AchievementsSocialModule : AchievementsSocialModule
	{
		// Token: 0x0600275E RID: 10078 RVA: 0x00559BC6 File Offset: 0x00557DC6
		public override void Initialize()
		{
			this._userStatsReceived = Callback<UserStatsReceived_t>.Create(new Callback<UserStatsReceived_t>.DispatchDelegate(this.OnUserStatsReceived));
			SteamUserStats.RequestCurrentStats();
			while (!this._areStatsReceived)
			{
				CoreSocialModule.Pulse();
				Thread.Sleep(10);
			}
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x00559BFB File Offset: 0x00557DFB
		public override void Shutdown()
		{
			this._userStatsReceived.Unregister();
			this.StoreStats();
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x00559C10 File Offset: 0x00557E10
		public override bool IsAchievementCompleted(string name)
		{
			bool flag;
			return SteamUserStats.GetAchievement(name, ref flag) && flag;
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x00559C28 File Offset: 0x00557E28
		public override byte[] GetEncryptionKey()
		{
			byte[] array = new byte[16];
			byte[] bytes = BitConverter.GetBytes(SteamUser.GetSteamID().m_SteamID);
			Array.Copy(bytes, array, 8);
			Array.Copy(bytes, 0, array, 8, 8);
			return array;
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x00559C5E File Offset: 0x00557E5E
		public override string GetSavePath()
		{
			return "/achievements-steam.dat";
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x00559C68 File Offset: 0x00557E68
		private int GetIntStat(string name)
		{
			int num;
			if (this._intStatCache.TryGetValue(name, out num))
			{
				return num;
			}
			if (SteamUserStats.GetStat(name, ref num))
			{
				this._intStatCache.Add(name, num);
			}
			return num;
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x00559CA0 File Offset: 0x00557EA0
		private float GetFloatStat(string name)
		{
			float num;
			if (this._floatStatCache.TryGetValue(name, out num))
			{
				return num;
			}
			if (SteamUserStats.GetStat(name, ref num))
			{
				this._floatStatCache.Add(name, num);
			}
			return num;
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x00559CD7 File Offset: 0x00557ED7
		private bool SetFloatStat(string name, float value)
		{
			this._floatStatCache[name] = value;
			return SteamUserStats.SetStat(name, value);
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x00559CED File Offset: 0x00557EED
		public override void UpdateIntStat(string name, int value)
		{
			if (this.GetIntStat(name) < value)
			{
				this.SetIntStat(name, value);
			}
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x00559D02 File Offset: 0x00557F02
		private bool SetIntStat(string name, int value)
		{
			this._intStatCache[name] = value;
			return SteamUserStats.SetStat(name, value);
		}

		// Token: 0x06002768 RID: 10088 RVA: 0x00559D18 File Offset: 0x00557F18
		public override void UpdateFloatStat(string name, float value)
		{
			if (this.GetFloatStat(name) < value)
			{
				this.SetFloatStat(name, value);
			}
		}

		// Token: 0x06002769 RID: 10089 RVA: 0x00559D2D File Offset: 0x00557F2D
		public override void StoreStats()
		{
			SteamUserStats.StoreStats();
		}

		// Token: 0x0600276A RID: 10090 RVA: 0x00559D35 File Offset: 0x00557F35
		public override void CompleteAchievement(string name)
		{
			SteamUserStats.SetAchievement(name);
		}

		// Token: 0x0600276B RID: 10091 RVA: 0x00559D3E File Offset: 0x00557F3E
		private void OnUserStatsReceived(UserStatsReceived_t results)
		{
			if (results.m_nGameID == 105600UL && results.m_steamIDUser == SteamUser.GetSteamID())
			{
				this._areStatsReceived = true;
			}
		}

		// Token: 0x04001FA2 RID: 8098
		private const string FILE_NAME = "/achievements-steam.dat";

		// Token: 0x04001FA3 RID: 8099
		private Callback<UserStatsReceived_t> _userStatsReceived;

		// Token: 0x04001FA4 RID: 8100
		private bool _areStatsReceived;

		// Token: 0x04001FA5 RID: 8101
		private Dictionary<string, int> _intStatCache = new Dictionary<string, int>();

		// Token: 0x04001FA6 RID: 8102
		private Dictionary<string, float> _floatStatCache = new Dictionary<string, float>();
	}
}
