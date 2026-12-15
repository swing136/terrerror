using System;
using System.Collections.Generic;
using ReLogic.OS;
using Terraria.Social.Base;
using Terraria.Social.Steam;
using Terraria.Social.WeGame;

namespace Terraria.Social
{
	// Token: 0x020002BD RID: 701
	public static class SocialAPI
	{
		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06002220 RID: 8736 RVA: 0x0052D288 File Offset: 0x0052B488
		public static SocialMode Mode
		{
			get
			{
				return SocialAPI._mode;
			}
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x0052D290 File Offset: 0x0052B490
		public static void Initialize(SocialMode? mode = null)
		{
			if (mode == null)
			{
				mode = new SocialMode?(SocialMode.None);
				if (Main.dedServ)
				{
					if (Program.LaunchParameters.ContainsKey("-steam"))
					{
						mode = new SocialMode?(SocialMode.Steam);
					}
				}
				else
				{
					mode = new SocialMode?(SocialMode.Steam);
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

		// Token: 0x06002222 RID: 8738 RVA: 0x0052D36C File Offset: 0x0052B56C
		public static void Shutdown()
		{
			SocialAPI._modules.Reverse();
			foreach (ISocialModule socialModule in SocialAPI._modules)
			{
				socialModule.Shutdown();
			}
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x0052D3C8 File Offset: 0x0052B5C8
		private static T LoadModule<T>() where T : ISocialModule, new()
		{
			T t = Activator.CreateInstance<T>();
			SocialAPI._modules.Add(t);
			return t;
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x0052D3EC File Offset: 0x0052B5EC
		private static T LoadModule<T>(T module) where T : ISocialModule
		{
			SocialAPI._modules.Add(module);
			return module;
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x0052D3FF File Offset: 0x0052B5FF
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

		// Token: 0x06002226 RID: 8742 RVA: 0x0052D420 File Offset: 0x0052B620
		private static void LoadSteam()
		{
			SocialAPI.LoadModule<Terraria.Social.Steam.CoreSocialModule>();
			SocialAPI.Friends = SocialAPI.LoadModule<Terraria.Social.Steam.FriendsSocialModule>();
			SocialAPI.Achievements = SocialAPI.LoadModule<Terraria.Social.Steam.AchievementsSocialModule>();
			SocialAPI.Cloud = SocialAPI.LoadModule<Terraria.Social.Steam.CloudSocialModule>();
			SocialAPI.Overlay = SocialAPI.LoadModule<Terraria.Social.Steam.OverlaySocialModule>();
			SocialAPI.Workshop = SocialAPI.LoadModule<Terraria.Social.Steam.WorkshopSocialModule>();
			SocialAPI.Platform = SocialAPI.LoadModule<Terraria.Social.Steam.PlatformSocialModule>();
			SocialAPI.DLCs = SocialAPI.LoadModule<Terraria.Social.Steam.DLCSocialModule>();
			if (Main.dedServ)
			{
				SocialAPI.Network = SocialAPI.LoadModule<Terraria.Social.Steam.NetServerSocialModule>();
			}
			else
			{
				SocialAPI.Network = SocialAPI.LoadModule<Terraria.Social.Steam.NetClientSocialModule>();
			}
			WeGameHelper.WriteDebugString("LoadSteam modules", new object[0]);
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x0052D4A8 File Offset: 0x0052B6A8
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

		// Token: 0x04001C8E RID: 7310
		private static SocialMode _mode;

		// Token: 0x04001C8F RID: 7311
		public static Terraria.Social.Base.FriendsSocialModule Friends;

		// Token: 0x04001C90 RID: 7312
		public static Terraria.Social.Base.AchievementsSocialModule Achievements;

		// Token: 0x04001C91 RID: 7313
		public static Terraria.Social.Base.CloudSocialModule Cloud;

		// Token: 0x04001C92 RID: 7314
		public static Terraria.Social.Base.NetSocialModule Network;

		// Token: 0x04001C93 RID: 7315
		public static Terraria.Social.Base.OverlaySocialModule Overlay;

		// Token: 0x04001C94 RID: 7316
		public static Terraria.Social.Base.WorkshopSocialModule Workshop;

		// Token: 0x04001C95 RID: 7317
		public static ServerJoinRequestsManager JoinRequests;

		// Token: 0x04001C96 RID: 7318
		public static Terraria.Social.Base.PlatformSocialModule Platform;

		// Token: 0x04001C97 RID: 7319
		public static Terraria.Social.Steam.DLCSocialModule DLCs;

		// Token: 0x04001C98 RID: 7320
		private static List<ISocialModule> _modules;
	}
}
