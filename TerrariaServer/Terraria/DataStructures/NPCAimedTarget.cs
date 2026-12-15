using System;
using Microsoft.Xna.Framework;
using Terraria.Enums;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE4 RID: 2788
	public struct NPCAimedTarget
	{
		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06005057 RID: 20567 RVA: 0x006D7524 File Offset: 0x006D5724
		public bool Invalid
		{
			get
			{
				return this.Type == NPCTargetType.None;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06005058 RID: 20568 RVA: 0x006D752F File Offset: 0x006D572F
		public Vector2 Center
		{
			get
			{
				return this.Position + this.Size / 2f;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06005059 RID: 20569 RVA: 0x006D754C File Offset: 0x006D574C
		public Vector2 Size
		{
			get
			{
				return new Vector2((float)this.Width, (float)this.Height);
			}
		}

		// Token: 0x0600505A RID: 20570 RVA: 0x006D7564 File Offset: 0x006D5764
		public NPCAimedTarget(NPC npc)
		{
			this.Type = NPCTargetType.NPC;
			this.Hitbox = npc.Hitbox;
			this.Width = npc.width;
			this.Height = npc.height;
			this.Position = npc.position;
			this.Velocity = npc.velocity;
		}

		// Token: 0x0600505B RID: 20571 RVA: 0x006D75B4 File Offset: 0x006D57B4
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

		// Token: 0x040077A0 RID: 30624
		public NPCTargetType Type;

		// Token: 0x040077A1 RID: 30625
		public Rectangle Hitbox;

		// Token: 0x040077A2 RID: 30626
		public int Width;

		// Token: 0x040077A3 RID: 30627
		public int Height;

		// Token: 0x040077A4 RID: 30628
		public Vector2 Position;

		// Token: 0x040077A5 RID: 30629
		public Vector2 Velocity;
	}
}
