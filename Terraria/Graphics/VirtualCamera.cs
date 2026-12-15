using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics
{
	// Token: 0x02000462 RID: 1122
	public struct VirtualCamera
	{
		// Token: 0x06002BB0 RID: 11184 RVA: 0x00597046 File Offset: 0x00595246
		public VirtualCamera(Player player)
		{
			this.Player = player;
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06002BB1 RID: 11185 RVA: 0x0059704F File Offset: 0x0059524F
		public Vector2 Position
		{
			get
			{
				return this.Center - this.Size * 0.5f;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x0059706C File Offset: 0x0059526C
		public Vector2 Size
		{
			get
			{
				return new Vector2((float)Main.maxScreenW, (float)Main.maxScreenH);
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06002BB3 RID: 11187 RVA: 0x0059707F File Offset: 0x0059527F
		public Vector2 Center
		{
			get
			{
				return this.Player.Center;
			}
		}

		// Token: 0x04005C54 RID: 23636
		public readonly Player Player;
	}
}
