using System;
using System.Collections.Generic;
using ReLogic.OS;
using Terraria.Social.Base;
using Terraria.Social.Steam;
using Terraria.Social.WeGame;

namespace Terraria.Social
{
	// Token: 0x02000310 RID: 784
	public static class SocialAPI
	{
		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060025D4 RID: 9684 RVA: 0x005549D3 File Offset: 0x00552BD3
		public static SocialMode Mode
		{
			get
			{
				return SocialAPI._mode;
			}
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x005549DC File Offset: 0x00552BDC
		public static void Initialize(SocialMode? mode = null)
		{
			if (mode == null)
			{
				mode = new SocialMode?(SocialMode.None);
				if (Main.dedServ)
				{
					if (Program.LaunchParameters.ContainsKey("-steam"))
					{
						mode = new SocialMode?(SocialMode.None);
					}
				}
				else
				{
					mode = new SocialMode?(SocialMode.None);
				}
			}
			SocialAPI._mode = mode.Value;
			SocialAPI._modules = new List<ISocialModule>();
			SocialAPI.JoinRequests = new ServerJoinRequestsManager();
			Main.OnTickForInternalCodeOnly += SocialAPI.JoinRequests.Update;
			SocialMode mode2 = SocialAPI.Mode;
			if (mode2 != SocialMode.Steam)
			{
				if (mode2 == SocialMode.WeGame)
				{
					SocialAPI.LoadWeGame();
				}
			}
			else
			{
				SocialAPI.LoadSteam();
			}
			foreach (ISocialModule socialModule in SocialAPI._modules)
			{
				socialModule.Initialize();
			}
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x00554AB8 File Offset: 0x00552CB8
		public static void Shutdown()
		{
			SocialAPI._modules.Reverse();
			foreach (ISocialModule socialModule in SocialAPI._modules)
			{
				socialModule.Shutdown();
			}
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x00554B14 File Offset: 0x00552D14
		private static T LoadModule<T>() where T : ISocialModule, new()
		{
			T t = Activator.CreateInstance<T>();
			SocialAPI._modules.Add(t);
			return t;
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x00554B38 File Offset: 0x00552D38
		private static T LoadModule<T>(T module) where T : ISocialModule
		{
			SocialAPI._modules.Add(module);
			return module;
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x00554B4B File Offset: 0x00552D4B
		private static void LoadDiscord()
		{
			if (Main.dedServ)
			{
				return;
			}
			if (ReLogic.OS.Platform.IsWindows || Environment.Is64BitOperatingSystem)
			{
				bool is64BitProcess = Environment.Is64BitProcess;
			}
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x0000B7AA File Offset: 0x000099AA
		private static void LoadSteam()
		{
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x00554B6C File Offset: 0x00552D6C
		private static void LoadWeGame()
		{
			SocialAPI.LoadModule<Terraria.Social.WeGame.CoreSocialModule>();
			SocialAPI.Cloud = SocialAPI.LoadModule<Terraria.Social.WeGame.CloudSocialModule>();
			SocialAPI.Friends = SocialAPI.LoadModule<Terraria.Social.WeGame.FriendsSocialModule>();
			SocialAPI.Overlay = SocialAPI.LoadModule<Terraria.Social.WeGame.OverlaySocialModule>();
			if (Main.dedServ)
			{
				SocialAPI.Network = SocialAPI.LoadModule<Terraria.Social.WeGame.NetServerSocialModule>();
			}
			else
			{
				SocialAPI.Network = SocialAPI.LoadModule<Terraria.Social.WeGame.NetClientSocialModule>();
			}
			WeGameHelper.WriteDebugString("LoadWeGame modules", new object[0]);
		}

		// Token: 0x04001F01 RID: 7937
		private static SocialMode _mode;

		// Token: 0x04001F02 RID: 7938
		public static Terraria.Social.Base.FriendsSocialModule Friends;

		// Token: 0x04001F03 RID: 7939
		public static Terraria.Social.Base.AchievementsSocialModule Achievements;

		// Token: 0x04001F04 RID: 7940
		public static Terraria.Social.Base.CloudSocialModule Cloud;

		// Token: 0x04001F05 RID: 7941
		public static Terraria.Social.Base.NetSocialModule Network;

		// Token: 0x04001F06 RID: 7942
		public static Terraria.Social.Base.OverlaySocialModule Overlay;

		// Token: 0x04001F07 RID: 7943
		public static Terraria.Social.Base.WorkshopSocialModule Workshop;

		// Token: 0x04001F08 RID: 7944
		public static ServerJoinRequestsManager JoinRequests;

		// Token: 0x04001F09 RID: 7945
		public static Terraria.Social.Base.PlatformSocialModule Platform;

		// Token: 0x04001F0A RID: 7946
		public static Terraria.Social.Steam.DLCSocialModule DLCs;

		// Token: 0x04001F0B RID: 7947
		private static List<ISocialModule> _modules;
	}
}
