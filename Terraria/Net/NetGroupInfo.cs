using System;
using System.Collections.Generic;

namespace Terraria.Net
{
	// Token: 0x02000375 RID: 885
	public class NetGroupInfo
	{
		// Token: 0x06002886 RID: 10374 RVA: 0x0055C7E0 File Offset: 0x0055A9E0
		public NetGroupInfo()
		{
			this._infoProviders = new List<NetGroupInfo.INetGroupInfoProvider>();
			this._infoProviders.Add(new NetGroupInfo.IPAddressInfoProvider());
			this._infoProviders.Add(new NetGroupInfo.SteamLobbyInfoProvider());
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x0055C848 File Offset: 0x0055AA48
		public string ComposeInfo()
		{
			List<string> list = new List<string>();
			foreach (NetGroupInfo.INetGroupInfoProvider netGroupInfoProvider in this._infoProviders)
			{
				if (netGroupInfoProvider.HasValidInfo)
				{
					string text = (int)netGroupInfoProvider.Id + this._separatorBetweenIdAndInfo[0] + netGroupInfoProvider.ProvideInfoNeededToJoin();
					string item = this.ConvertToSafeInfo(text);
					list.Add(item);
				}
			}
			return string.Join(this._separatorBetweenInfos[0], list.ToArray());
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x0055C8E8 File Offset: 0x0055AAE8
		public Dictionary<NetGroupInfo.InfoProviderId, string> DecomposeInfo(string info)
		{
			Dictionary<NetGroupInfo.InfoProviderId, string> dictionary = new Dictionary<NetGroupInfo.InfoProviderId, string>();
			foreach (string text in info.Split(this._separatorBetweenInfos, StringSplitOptions.RemoveEmptyEntries))
			{
				string[] array2 = this.ConvertFromSafeInfo(text).Split(this._separatorBetweenIdAndInfo, StringSplitOptions.RemoveEmptyEntries);
				int key;
				if (array2.Length == 2 && int.TryParse(array2[0], out key))
				{
					dictionary[(NetGroupInfo.InfoProviderId)key] = array2[1];
				}
			}
			return dictionary;
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x0055C951 File Offset: 0x0055AB51
		private string ConvertToSafeInfo(string text)
		{
			return Uri.EscapeDataString(text);
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x0055C959 File Offset: 0x0055AB59
		private string ConvertFromSafeInfo(string text)
		{
			return Uri.UnescapeDataString(text);
		}

		// Token: 0x04002033 RID: 8243
		private readonly string[] _separatorBetweenInfos = new string[]
		{
			", "
		};

		// Token: 0x04002034 RID: 8244
		private readonly string[] _separatorBetweenIdAndInfo = new string[]
		{
			":"
		};

		// Token: 0x04002035 RID: 8245
		private List<NetGroupInfo.INetGroupInfoProvider> _infoProviders;

		// Token: 0x02000376 RID: 886
		public enum InfoProviderId
		{
			// Token: 0x04002037 RID: 8247
			IPAddress,
			// Token: 0x04002038 RID: 8248
			Steam
		}

		// Token: 0x02000377 RID: 887
		private interface INetGroupInfoProvider
		{
			// Token: 0x1700037A RID: 890
			// (get) Token: 0x0600288B RID: 10379
			NetGroupInfo.InfoProviderId Id { get; }

			// Token: 0x1700037B RID: 891
			// (get) Token: 0x0600288C RID: 10380
			bool HasValidInfo { get; }

			// Token: 0x0600288D RID: 10381
			string ProvideInfoNeededToJoin();
		}

		// Token: 0x02000378 RID: 888
		private class IPAddressInfoProvider : NetGroupInfo.INetGroupInfoProvider
		{
			// Token: 0x1700037C RID: 892
			// (get) Token: 0x0600288E RID: 10382 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public NetGroupInfo.InfoProviderId Id
			{
				get
				{
					return NetGroupInfo.InfoProviderId.IPAddress;
				}
			}

			// Token: 0x1700037D RID: 893
			// (get) Token: 0x0600288F RID: 10383 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public bool HasValidInfo
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06002890 RID: 10384 RVA: 0x0055711E File Offset: 0x0055531E
			public string ProvideInfoNeededToJoin()
			{
				return "";
			}
		}

		// Token: 0x02000379 RID: 889
		private class SteamLobbyInfoProvider : NetGroupInfo.INetGroupInfoProvider
		{
			// Token: 0x1700037E RID: 894
			// (get) Token: 0x06002892 RID: 10386 RVA: 0x0003AE5D File Offset: 0x0003905D
			public NetGroupInfo.InfoProviderId Id
			{
				get
				{
					return NetGroupInfo.InfoProviderId.Steam;
				}
			}

			// Token: 0x1700037F RID: 895
			// (get) Token: 0x06002893 RID: 10387 RVA: 0x0055C961 File Offset: 0x0055AB61
			public bool HasValidInfo
			{
				get
				{
					return Main.LobbyId > 0UL;
				}
			}

			// Token: 0x06002894 RID: 10388 RVA: 0x0055C96C File Offset: 0x0055AB6C
			public string ProvideInfoNeededToJoin()
			{
				return Main.LobbyId.ToString();
			}
		}
	}
}
