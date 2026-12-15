using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameInput
{
	// Token: 0x0200014E RID: 334
	public class SmartSelectGamepadPointer
	{
		// Token: 0x06001AE2 RID: 6882 RVA: 0x0051B0C3 File Offset: 0x005192C3
		public bool ShouldBeUsed()
		{
			return PlayerInput.UsingGamepad && Main.LocalPlayer.controlTorch && Main.SmartCursorIsUsed;
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x0051B0E0 File Offset: 0x005192E0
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

		// Token: 0x06001AE4 RID: 6884 RVA: 0x0051B1C9 File Offset: 0x005193C9
		public void UpdateSize(Vector2 size)
		{
			this._size = size;
		}

		// Token: 0x06001AE5 RID: 6885 RVA: 0x0051B1D2 File Offset: 0x005193D2
		public void UpdateCenter(Vector2 center)
		{
			this._center = center;
		}

		// Token: 0x06001AE6 RID: 6886 RVA: 0x0051B1DC File Offset: 0x005193DC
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

		// Token: 0x04001668 RID: 5736
		private Vector2 _size;

		// Token: 0x04001669 RID: 5737
		private Vector2 _center;

		// Token: 0x0400166A RID: 5738
		private Vector2 _distUniform = new Vector2(80f, 64f);
	}
}
