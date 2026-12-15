using System;
using Microsoft.Xna.Framework;
using Terraria.Enums;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE5 RID: 2789
	public struct NPCAimedTarget
	{
		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06005060 RID: 20576 RVA: 0x006D9250 File Offset: 0x006D7450
		public bool Invalid
		{
			get
			{
				return this.Type == NPCTargetType.None;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06005061 RID: 20577 RVA: 0x006D925B File Offset: 0x006D745B
		public Vector2 Center
		{
			get
			{
				return this.Position + this.Size / 2f;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06005062 RID: 20578 RVA: 0x006D9278 File Offset: 0x006D7478
		public Vector2 Size
		{
			get
			{
				return new Vector2((float)this.Width, (float)this.Height);
			}
		}

		// Token: 0x06005063 RID: 20579 RVA: 0x006D9290 File Offset: 0x006D7490
		public NPCAimedTarget(NPC npc)
		{
			this.Type = NPCTargetType.NPC;
			this.Hitbox = npc.Hitbox;
			this.Width = npc.width;
			this.Height = npc.height;
			this.Position = npc.position;
			this.Velocity = npc.velocity;
		}

		// Token: 0x06005064 RID: 20580 RVA: 0x006D92E0 File Offset: 0x006D74E0
		public NPCAimedTarget(Player player, bool ignoreTank = true)
		{
			this.Type = NPCTargetType.Player;
			this.Hitbox = player.Hitbox;
			this.Width = player.width;
			this.Height = player.height;
			this.Position = player.position;
			this.Velocity = player.velocity;
			if (!ignoreTank && player.tankPet > -1)
			{
				Projectile projectile = Main.projectile[player.tankPet];
				this.Type = NPCTargetType.PlayerTankPet;
				this.Hitbox = projectile.Hitbox;
				this.Width = projectile.width;
				this.Height = projectile.height;
				this.Position = projectile.position;
				this.Velocity = projectile.velocity;
			}
		}

		// Token: 0x040077A7 RID: 30631
		public NPCTargetType Type;

		// Token: 0x040077A8 RID: 30632
		public Rectangle Hitbox;

		// Token: 0x040077A9 RID: 30633
		public int Width;

		// Token: 0x040077AA RID: 30634
		public int Height;

		// Token: 0x040077AB RID: 30635
		public Vector2 Position;

		// Token: 0x040077AC RID: 30636
		public Vector2 Velocity;
	}
}
