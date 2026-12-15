using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x0200052E RID: 1326
	public struct PlayerPettingInfo
	{
		// Token: 0x06003047 RID: 12359 RVA: 0x005B7F3C File Offset: 0x005B613C
		public PlayerPettingInfo(NPC npc, Vector2 offsetFromPet, bool isPetSmall)
		{
			this.isPetting = false;
			this.npc = npc.whoAmI;
			this.proj = -1;
			this.type = npc.type;
			this.offsetFromPet = offsetFromPet;
			this.isPetSmall = isPetSmall;
			this.mount = false;
		}

		// Token: 0x06003048 RID: 12360 RVA: 0x005B7F79 File Offset: 0x005B6179
		public PlayerPettingInfo(Projectile proj, Vector2 offsetFromPet, bool isPetSmall)
		{
			this.isPetting = false;
			this.npc = -1;
			this.proj = proj.whoAmI;
			this.type = proj.type;
			this.offsetFromPet = offsetFromPet;
			this.isPetSmall = isPetSmall;
			this.mount = false;
		}

		// Token: 0x06003049 RID: 12361 RVA: 0x005B7FB6 File Offset: 0x005B61B6
		public PlayerPettingInfo(int mountId, bool isPetSmall)
		{
			this.isPetting = false;
			this.npc = -1;
			this.proj = -1;
			this.type = mountId;
			this.offsetFromPet = Vector2.Zero;
			this.isPetSmall = isPetSmall;
			this.mount = true;
		}

		// Token: 0x0600304A RID: 12362 RVA: 0x005B7FF0 File Offset: 0x005B61F0
		public bool TryGetTarget(out Entity target)
		{
			if (this.npc >= 0)
			{
				NPC npc = Main.npc[this.npc];
				target = npc;
				return npc.active && npc.type == this.type;
			}
			if (this.mount)
			{
				target = null;
				return true;
			}
			Projectile projectile = Main.projectile[this.proj];
			target = projectile;
			return projectile.active && projectile.type == this.type;
		}

		// Token: 0x0400600C RID: 24588
		public bool isPetting;

		// Token: 0x0400600D RID: 24589
		public int npc;

		// Token: 0x0400600E RID: 24590
		public int proj;

		// Token: 0x0400600F RID: 24591
		public int type;

		// Token: 0x04006010 RID: 24592
		public bool mount;

		// Token: 0x04006011 RID: 24593
		public Vector2 offsetFromPet;

		// Token: 0x04006012 RID: 24594
		public bool isPetSmall;
	}
}
