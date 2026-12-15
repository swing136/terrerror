using System;
using rail;
using Terraria.Social.Base;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000314 RID: 788
	public class FriendsSocialModule : FriendsSocialModule
	{
		// Token: 0x06002609 RID: 9737 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Initialize()
		{
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Shutdown()
		{
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x00555408 File Offset: 0x00553608
		public override string GetUsername()
		{
			string text;
			rail_api.RailFactory().RailPlayer().GetPlayerName(ref text);
			WeGameHelper.WriteDebugString("GetUsername by wegame" + text, new object[0]);
			return text;
		}

		// Token: 0x0600260C RID: 9740 RVA: 0x0055543E File Offset: 0x0055363E
		public override void OpenJoinInterface()
		{
			WeGameHelper.WriteDebugString("OpenJoinInterface by wegame", new object[0]);
			rail_api.RailFactory().RailFloatingWindow().AsyncShowRailFloatingWindow(10, "");
		}
	}
}
