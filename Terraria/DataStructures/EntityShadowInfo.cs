using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000A81 RID: 2689
	public struct EntityShadowInfo
	{
		// Token: 0x06004F50 RID: 20304 RVA: 0x006D5A84 File Offset: 0x006D3C84
		public void CopyPlayer(Player player)
		{
			this.Position = player.position;
			this.Rotation = player.fullRotation;
			this.Origin = player.fullRotationOrigin;
			this.Direction = player.direction;
			this.GravityDirection = (int)player.gravDir;
			this.BodyFrameIndex = player.bodyFrame.Y / player.bodyFrame.Height;
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06004F51 RID: 20305 RVA: 0x006D5AEB File Offset: 0x006D3CEB
		public Vector2 HeadgearOffset
		{
			get
			{
				return Main.OffsetsPlayerHeadgear[this.BodyFrameIndex];
			}
		}

		// Token: 0x04007696 RID: 30358
		public Vector2 Position;

		// Token: 0x04007697 RID: 30359
		public float Rotation;

		// Token: 0x04007698 RID: 30360
		public Vector2 Origin;

		// Token: 0x04007699 RID: 30361
		public int Direction;

		// Token: 0x0400769A RID: 30362
		public int GravityDirection;

		// Token: 0x0400769B RID: 30363
		public int BodyFrameIndex;
	}
}
