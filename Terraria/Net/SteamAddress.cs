using System;
using Steamworks;

namespace Terraria.Net
{
	// Token: 0x0200037D RID: 893
	public class SteamAddress : RemoteAddress
	{
		// Token: 0x0600289F RID: 10399 RVA: 0x0055C9D4 File Offset: 0x0055ABD4
		public SteamAddress(CSteamID steamId)
		{
			this.Type = AddressType.Steam;
			this.SteamId = steamId;
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x0055C9EA File Offset: 0x0055ABEA
		public override string ToString()
		{
			return this.GetIdentifier() + " (" + this.GetFriendlyName() + ")";
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x0055CA08 File Offset: 0x0055AC08
		public override string GetIdentifier()
		{
			string str = (this.SteamId.m_SteamID % 2UL).ToString();
			string str2 = ((this.SteamId.m_SteamID - (76561197960265728UL + this.SteamId.m_SteamID % 2UL)) / 2UL).ToString();
			return "STEAM_0:" + str + ":" + str2;
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x0055CA70 File Offset: 0x0055AC70
		public override bool IsLocalHost()
		{
			return Program.LaunchParameters.ContainsKey("-localsteamid") && Program.LaunchParameters["-localsteamid"].Equals(this.SteamId.m_SteamID.ToString());
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x0055CAB7 File Offset: 0x0055ACB7
		public override string GetFriendlyName()
		{
			if (this._friendlyName == null)
			{
				this._friendlyName = SteamFriends.GetFriendPersonaName(this.SteamId);
			}
			return this._friendlyName;
		}

		// Token: 0x04002041 RID: 8257
		public readonly CSteamID SteamId;

		// Token: 0x04002042 RID: 8258
		private string _friendlyName;
	}
}
