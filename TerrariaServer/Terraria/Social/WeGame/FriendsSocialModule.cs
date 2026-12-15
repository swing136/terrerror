using System;
using rail;
using Terraria.Social.Base;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002C1 RID: 705
	public class FriendsSocialModule : FriendsSocialModule
	{
		// Token: 0x06002255 RID: 8789 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Initialize()
		{
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Shutdown()
		{
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x0052DD44 File Offset: 0x0052BF44
		public override string GetUsername()
		{
			string text;
			rail_api.RailFactory().RailPlayer().GetPlayerName(ref text);
			WeGameHelper.WriteDebugString("GetUsername by wegame" + text, new object[0]);
			return text;
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x0052DD7A File Offset: 0x0052BF7A
		public override void OpenJoinInterface()
		{
			WeGameHelper.WriteDebugString("OpenJoinInterface by wegame", new object[0]);
			rail_api.RailFactory().RailFloatingWindow().AsyncShowRailFloatingWindow(10, "");
		}
	}
}
