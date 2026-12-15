using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics
{
	// Token: 0x0200044E RID: 1102
	public struct VirtualCamera
	{
		// Token: 0x06002A2F RID: 10799 RVA: 0x0058A356 File Offset: 0x00588556
		public VirtualCamera(Player player)
		{
			this.Player = player;
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06002A30 RID: 10800 RVA: 0x0058A35F File Offset: 0x0058855F
		public Vector2 Position
		{
			get
			{
				return this.Center - this.Size * 0.5f;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06002A31 RID: 10801 RVA: 0x0058A37C File Offset: 0x0058857C
		public Vector2 Size
		{
			get
			{
				return new Vector2((float)Main.maxScreenW, (float)Main.maxScreenH);
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06002A32 RID: 10802 RVA: 0x0058A38F File Offset: 0x0058858F
		public Vector2 Center
		{
			get
			{
				return this.Player.Center;
			}
		}

		// Token: 0x04005B4D RID: 23373
		public readonly Player Player;
	}
}
