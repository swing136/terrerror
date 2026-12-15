using System;
using Terraria.GameContent;
using Terraria.GameContent.NetModules;
using Terraria.Net;

namespace Terraria.Initializers
{
	// Token: 0x020003A7 RID: 935
	public static class NetworkInitializer
	{
		// Token: 0x060028B0 RID: 10416 RVA: 0x00560F74 File Offset: 0x0055F174
		public static void Load()
		{
			NetManager.Instance.Register<NetLiquidModule>();
			NetManager.Instance.Register<NetTextModule>();
			NetManager.Instance.Register<NetPingModule>();
			NetManager.Instance.Register<NetAmbienceModule>();
			NetManager.Instance.Register<NetBestiaryModule>();
			NetManager.Instance.Register<NetCreativeUnlocksModule>();
			NetManager.Instance.Register<NetCreativePowersModule>();
			NetManager.Instance.Register<NetCreativeUnlocksPlayerReportModule>();
			NetManager.Instance.Register<NetTeleportPylonModule>();
			NetManager.Instance.Register<NetParticlesModule>();
			NetManager.Instance.Register<NetCreativePowerPermissionsModule>();
			NetManager.Instance.Register<BannerSystem.NetBannersModule>();
			NetManager.Instance.Register<CraftingRequests.NetCraftingRequestsModule>();
			NetManager.Instance.Register<LeashedEntity.NetModule>();
			NetManager.Instance.Register<UnbreakableWallScan.NetModule>();
		}
	}
}
