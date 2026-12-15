using System;
using Steamworks;

namespace Terraria.Net
{
	// Token: 0x02000365 RID: 869
	public class SteamAddress : RemoteAddress
	{
		// Token: 0x060026D5 RID: 9941 RVA: 0x00541051 File Offset: 0x0053F251
		public SteamAddress(CSteamID steamId)
		{
			this.Type = AddressType.Steam;
			this.SteamId = steamId;
		}

		// Token: 0x060026D6 RID: 9942 RVA: 0x00541067 File Offset: 0x0053F267
		public override string ToString()
		{
			return this.GetIdentifier() + " (" + this.GetFriendlyName() + ")";
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x00541084 File Offset: 0x0053F284
		public override string GetIdentifier()
		{
			string str = (this.SteamId.m_SteamID % 2UL).ToString();
			string str2 = ((this.SteamId.m_SteamID - (76561197960265728UL + this.SteamId.m_SteamID % 2UL)) / 2UL).ToString();
			return "STEAM_0:" + str + ":" + str2;
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x005410EC File Offset: 0x0053F2EC
		public override bool IsLocalHost()
		{
			return Program.LaunchParameters.ContainsKey("-localsteamid") && Program.LaunchParameters["-localsteamid"].Equals(this.SteamId.m_SteamID.ToString());
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x00541133 File Offset: 0x0053F333
		public override string GetFriendlyName()
		{
			if (this._friendlyName == null)
			{
				this._friendlyName = SteamFriends.GetFriendPersonaName(this.SteamId);
			}
			return this._friendlyName;
		}

		// Token: 0x04001F01 RID: 7937
		public readonly CSteamID SteamId;

		// Token: 0x04001F02 RID: 7938
		private string _friendlyName;
	}
}
