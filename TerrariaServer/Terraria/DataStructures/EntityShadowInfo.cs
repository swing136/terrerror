using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000A73 RID: 2675
	public struct EntityShadowInfo
	{
		// Token: 0x06004EEF RID: 20207 RVA: 0x006D2AF0 File Offset: 0x006D0CF0
		public void CopyPlayer(Player player)
		{
			this.Position = player.position;
			this.Rotation = player.fullRotation;
			this.Origin = player.fullRotationOrigin;
			this.Direction = player.direction;
			this.GravityDirection = (int)player.gravDir;
			this.BodyFrameIndex = player.bodyFrame.Y / player.bodyFrame.Height;
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06004EF0 RID: 20208 RVA: 0x006D2B57 File Offset: 0x006D0D57
		public Vector2 HeadgearOffset
		{
			get
			{
				return Main.OffsetsPlayerHeadgear[this.BodyFrameIndex];
			}
		}

		// Token: 0x04007660 RID: 30304
		public Vector2 Position;

		// Token: 0x04007661 RID: 30305
		public float Rotation;

		// Token: 0x04007662 RID: 30306
		public Vector2 Origin;

		// Token: 0x04007663 RID: 30307
		public int Direction;

		// Token: 0x04007664 RID: 30308
		public int GravityDirection;

		// Token: 0x04007665 RID: 30309
		public int BodyFrameIndex;
	}
}
