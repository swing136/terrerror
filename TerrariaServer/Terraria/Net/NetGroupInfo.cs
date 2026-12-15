using System;
using System.Collections.Generic;

namespace Terraria.Net
{
	// Token: 0x02000355 RID: 853
	public class NetGroupInfo
	{
		// Token: 0x0600268D RID: 9869 RVA: 0x00540468 File Offset: 0x0053E668
		public NetGroupInfo()
		{
			this._infoProviders = new List<NetGroupInfo.INetGroupInfoProvider>();
			this._infoProviders.Add(new NetGroupInfo.IPAddressInfoProvider());
			this._infoProviders.Add(new NetGroupInfo.SteamLobbyInfoProvider());
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x005404D0 File Offset: 0x0053E6D0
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

		// Token: 0x0600268F RID: 9871 RVA: 0x00540570 File Offset: 0x0053E770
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

		// Token: 0x06002690 RID: 9872 RVA: 0x005405D9 File Offset: 0x0053E7D9
		private string ConvertToSafeInfo(string text)
		{
			return Uri.EscapeDataString(text);
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x005405E1 File Offset: 0x0053E7E1
		private string ConvertFromSafeInfo(string text)
		{
			return Uri.UnescapeDataString(text);
		}

		// Token: 0x04001ED7 RID: 7895
		private readonly string[] _separatorBetweenInfos = new string[]
		{
			", "
		};

		// Token: 0x04001ED8 RID: 7896
		private readonly string[] _separatorBetweenIdAndInfo = new string[]
		{
			":"
		};

		// Token: 0x04001ED9 RID: 7897
		private List<NetGroupInfo.INetGroupInfoProvider> _infoProviders;

		// Token: 0x02000356 RID: 854
		public enum InfoProviderId
		{
			// Token: 0x04001EDB RID: 7899
			IPAddress,
			// Token: 0x04001EDC RID: 7900
			Steam
		}

		// Token: 0x02000357 RID: 855
		private interface INetGroupInfoProvider
		{
			// Token: 0x17000320 RID: 800
			// (get) Token: 0x06002692 RID: 9874
			NetGroupInfo.InfoProviderId Id { get; }

			// Token: 0x17000321 RID: 801
			// (get) Token: 0x06002693 RID: 9875
			bool HasValidInfo { get; }

			// Token: 0x06002694 RID: 9876
			string ProvideInfoNeededToJoin();
		}

		// Token: 0x02000358 RID: 856
		private class IPAddressInfoProvider : NetGroupInfo.INetGroupInfoProvider
		{
			// Token: 0x17000322 RID: 802
			// (get) Token: 0x06002695 RID: 9877 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public NetGroupInfo.InfoProviderId Id
			{
				get
				{
					return NetGroupInfo.InfoProviderId.IPAddress;
				}
			}

			// Token: 0x17000323 RID: 803
			// (get) Token: 0x06002696 RID: 9878 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public bool HasValidInfo
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06002697 RID: 9879 RVA: 0x0052FA5A File Offset: 0x0052DC5A
			public string ProvideInfoNeededToJoin()
			{
				return "";
			}
		}

		// Token: 0x02000359 RID: 857
		private class SteamLobbyInfoProvider : NetGroupInfo.INetGroupInfoProvider
		{
			// Token: 0x17000324 RID: 804
			// (get) Token: 0x06002699 RID: 9881 RVA: 0x0012871C File Offset: 0x0012691C
			public NetGroupInfo.InfoProviderId Id
			{
				get
				{
					return NetGroupInfo.InfoProviderId.Steam;
				}
			}

			// Token: 0x17000325 RID: 805
			// (get) Token: 0x0600269A RID: 9882 RVA: 0x005405E9 File Offset: 0x0053E7E9
			public bool HasValidInfo
			{
				get
				{
					return Main.LobbyId > 0UL;
				}
			}

			// Token: 0x0600269B RID: 9883 RVA: 0x005405F4 File Offset: 0x0053E7F4
			public string ProvideInfoNeededToJoin()
			{
				return Main.LobbyId.ToString();
			}
		}
	}
}
