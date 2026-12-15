using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x0200052B RID: 1323
	public struct PlayerPettingInfo
	{
		// Token: 0x06003001 RID: 12289 RVA: 0x005B8B7C File Offset: 0x005B6D7C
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

		// Token: 0x06003002 RID: 12290 RVA: 0x005B8BB9 File Offset: 0x005B6DB9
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

		// Token: 0x06003003 RID: 12291 RVA: 0x005B8BF6 File Offset: 0x005B6DF6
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

		// Token: 0x06003004 RID: 12292 RVA: 0x005B8C30 File Offset: 0x005B6E30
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

		// Token: 0x04006023 RID: 24611
		public bool isPetting;

		// Token: 0x04006024 RID: 24612
		public int npc;

		// Token: 0x04006025 RID: 24613
		public int proj;

		// Token: 0x04006026 RID: 24614
		public int type;

		// Token: 0x04006027 RID: 24615
		public bool mount;

		// Token: 0x04006028 RID: 24616
		public Vector2 offsetFromPet;

		// Token: 0x04006029 RID: 24617
		public bool isPetSmall;
	}
}
