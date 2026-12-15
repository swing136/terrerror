using System;
using System.Collections.Generic;
using System.Threading;
using Steamworks;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x020002F1 RID: 753
	public class AchievementsSocialModule : AchievementsSocialModule
	{
		// Token: 0x0600239B RID: 9115 RVA: 0x00532297 File Offset: 0x00530497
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

		// Token: 0x0600239C RID: 9116 RVA: 0x005322CC File Offset: 0x005304CC
		public override void Shutdown()
		{
			this._userStatsReceived.Unregister();
			this.StoreStats();
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x005322E0 File Offset: 0x005304E0
		public override bool IsAchievementCompleted(string name)
		{
			bool flag;
			return SteamUserStats.GetAchievement(name, ref flag) && flag;
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x005322F8 File Offset: 0x005304F8
		public override byte[] GetEncryptionKey()
		{
			byte[] array = new byte[16];
			byte[] bytes = BitConverter.GetBytes(SteamUser.GetSteamID().m_SteamID);
			Array.Copy(bytes, array, 8);
			Array.Copy(bytes, 0, array, 8, 8);
			return array;
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x0053232E File Offset: 0x0053052E
		public override string GetSavePath()
		{
			return "/achievements-steam.dat";
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x00532338 File Offset: 0x00530538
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

		// Token: 0x060023A1 RID: 9121 RVA: 0x00532370 File Offset: 0x00530570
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

		// Token: 0x060023A2 RID: 9122 RVA: 0x005323A7 File Offset: 0x005305A7
		private bool SetFloatStat(string name, float value)
		{
			this._floatStatCache[name] = value;
			return SteamUserStats.SetStat(name, value);
		}

		// Token: 0x060023A3 RID: 9123 RVA: 0x005323BD File Offset: 0x005305BD
		public override void UpdateIntStat(string name, int value)
		{
			if (this.GetIntStat(name) < value)
			{
				this.SetIntStat(name, value);
			}
		}

		// Token: 0x060023A4 RID: 9124 RVA: 0x005323D2 File Offset: 0x005305D2
		private bool SetIntStat(string name, int value)
		{
			this._intStatCache[name] = value;
			return SteamUserStats.SetStat(name, value);
		}

		// Token: 0x060023A5 RID: 9125 RVA: 0x005323E8 File Offset: 0x005305E8
		public override void UpdateFloatStat(string name, float value)
		{
			if (this.GetFloatStat(name) < value)
			{
				this.SetFloatStat(name, value);
			}
		}

		// Token: 0x060023A6 RID: 9126 RVA: 0x005323FD File Offset: 0x005305FD
		public override void StoreStats()
		{
			SteamUserStats.StoreStats();
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x00532405 File Offset: 0x00530605
		public override void CompleteAchievement(string name)
		{
			SteamUserStats.SetAchievement(name);
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x0053240E File Offset: 0x0053060E
		private void OnUserStatsReceived(UserStatsReceived_t results)
		{
			if (results.m_nGameID == 105600UL && results.m_steamIDUser == SteamUser.GetSteamID())
			{
				this._areStatsReceived = true;
			}
		}

		// Token: 0x04001D29 RID: 7465
		private const string FILE_NAME = "/achievements-steam.dat";

		// Token: 0x04001D2A RID: 7466
		private Callback<UserStatsReceived_t> _userStatsReceived;

		// Token: 0x04001D2B RID: 7467
		private bool _areStatsReceived;

		// Token: 0x04001D2C RID: 7468
		private Dictionary<string, int> _intStatCache = new Dictionary<string, int>();

		// Token: 0x04001D2D RID: 7469
		private Dictionary<string, float> _floatStatCache = new Dictionary<string, float>();
	}
}
