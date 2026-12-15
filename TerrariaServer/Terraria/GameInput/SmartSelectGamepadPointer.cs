using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameInput
{
	// Token: 0x020004B8 RID: 1208
	public class SmartSelectGamepadPointer
	{
		// Token: 0x06002CC8 RID: 11464 RVA: 0x005A2B7B File Offset: 0x005A0D7B
		public bool ShouldBeUsed()
		{
			return PlayerInput.UsingGamepad && Main.LocalPlayer.controlTorch && Main.SmartCursorIsUsed;
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x005A2B98 File Offset: 0x005A0D98
		public void SmartSelectLookup_GetTargetTile(Player player, out int tX, out int tY)
		{
			tX = (int)(((float)Main.mouseX + Main.screenPosition.X) / 16f);
			tY = (int)(((float)Main.mouseY + Main.screenPosition.Y) / 16f);
			if (player.gravDir == -1f)
			{
				tY = (int)((Main.screenPosition.Y + (float)Main.screenHeight - (float)Main.mouseY) / 16f);
			}
			if (!this.ShouldBeUsed())
			{
				return;
			}
			Point point = this.GetPointerPosition().ToPoint();
			tX = (int)(((float)point.X + Main.screenPosition.X) / 16f);
			tY = (int)(((float)point.Y + Main.screenPosition.Y) / 16f);
			if (player.gravDir == -1f)
			{
				tY = (int)((Main.screenPosition.Y + (float)Main.screenHeight - (float)point.Y) / 16f);
			}
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x005A2C81 File Offset: 0x005A0E81
		public void UpdateSize(Vector2 size)
		{
			this._size = size;
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x005A2C8A File Offset: 0x005A0E8A
		public void UpdateCenter(Vector2 center)
		{
			this._center = center;
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x005A2C94 File Offset: 0x005A0E94
		public Vector2 GetPointerPosition()
		{
			Vector2 vector = (new Vector2((float)Main.mouseX, (float)Main.mouseY) - this._center) / this._size;
			float num = Math.Abs(vector.X);
			if (num < Math.Abs(vector.Y))
			{
				num = Math.Abs(vector.Y);
			}
			if (num > 1f)
			{
				vector /= num;
			}
			vector *= Main.GameViewMatrix.RenderZoom.X;
			return vector * this._distUniform + this._center;
		}

		// Token: 0x04005DEF RID: 24047
		private Vector2 _size;

		// Token: 0x04005DF0 RID: 24048
		private Vector2 _center;

		// Token: 0x04005DF1 RID: 24049
		private Vector2 _distUniform = new Vector2(80f, 64f);
	}
}
