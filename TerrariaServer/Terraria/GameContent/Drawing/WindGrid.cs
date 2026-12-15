using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x0200090C RID: 2316
	public class WindGrid
	{
		// Token: 0x060047D4 RID: 18388 RVA: 0x0069D65F File Offset: 0x0069B85F
		public void SetSize(int targetWidth, int targetHeight)
		{
			this._width = Math.Max(this._width, targetWidth);
			this._height = Math.Max(this._height, targetHeight);
			this.ResizeGrid();
		}

		// Token: 0x060047D5 RID: 18389 RVA: 0x0069D68B File Offset: 0x0069B88B
		public void Update()
		{
			this._gameTime++;
			if (Main.SettingsEnabled_TilesSwayInWind)
			{
				this.ScanPlayers();
			}
		}

		// Token: 0x060047D6 RID: 18390 RVA: 0x0069D6A8 File Offset: 0x0069B8A8
		public void GetWindTime(int tileX, int tileY, int timeThreshold, out int windTimeLeft, out int directionX, out int directionY)
		{
			WindGrid.WindCoord windCoord = this._grid[tileX % this._width, tileY % this._height];
			directionX = windCoord.DirectionX;
			directionY = windCoord.DirectionY;
			if (windCoord.Time + timeThreshold < this._gameTime)
			{
				windTimeLeft = 0;
				return;
			}
			windTimeLeft = this._gameTime - windCoord.Time;
		}

		// Token: 0x060047D7 RID: 18391 RVA: 0x0069D708 File Offset: 0x0069B908
		private void ResizeGrid()
		{
			if (this._width <= this._grid.GetLength(0) && this._height <= this._grid.GetLength(1))
			{
				return;
			}
			this._grid = new WindGrid.WindCoord[this._width, this._height];
		}

		// Token: 0x060047D8 RID: 18392 RVA: 0x0069D758 File Offset: 0x0069B958
		private void SetWindTime(int tileX, int tileY, int directionX, int directionY)
		{
			int num = tileX % this._width;
			int num2 = tileY % this._height;
			this._grid[num, num2].Time = this._gameTime;
			this._grid[num, num2].DirectionX = directionX;
			this._grid[num, num2].DirectionY = directionY;
		}

		// Token: 0x060047D9 RID: 18393 RVA: 0x0069D7B8 File Offset: 0x0069B9B8
		private void ScanPlayers()
		{
			if (Main.netMode == 0)
			{
				this.ScanPlayer(Main.myPlayer);
				return;
			}
			if (Main.netMode == 1)
			{
				for (int i = 0; i < 255; i++)
				{
					this.ScanPlayer(i);
				}
			}
		}

		// Token: 0x060047DA RID: 18394 RVA: 0x0069D7F8 File Offset: 0x0069B9F8
		private void ScanPlayer(int i)
		{
			Player player = Main.player[i];
			if (!player.active || player.dead || (player.velocity.X == 0f && player.velocity.Y == 0f))
			{
				return;
			}
			if (!Utils.CenteredRectangle(Main.Camera.Center, Main.Camera.UnscaledSize).Intersects(player.Hitbox))
			{
				return;
			}
			if (player.velocity.HasNaNs())
			{
				return;
			}
			int directionX = Math.Sign(player.velocity.X);
			int directionY = Math.Sign(player.velocity.Y);
			foreach (Point point in Collision.GetTilesIn(player.TopLeft, player.BottomRight))
			{
				this.SetWindTime(point.X, point.Y, directionX, directionY);
			}
		}

		// Token: 0x0400721C RID: 29212
		private WindGrid.WindCoord[,] _grid = new WindGrid.WindCoord[1, 1];

		// Token: 0x0400721D RID: 29213
		private int _width = 1;

		// Token: 0x0400721E RID: 29214
		private int _height = 1;

		// Token: 0x0400721F RID: 29215
		private int _gameTime;

		// Token: 0x0200090D RID: 2317
		private struct WindCoord
		{
			// Token: 0x04007220 RID: 29216
			public int Time;

			// Token: 0x04007221 RID: 29217
			public int DirectionX;

			// Token: 0x04007222 RID: 29218
			public int DirectionY;
		}
	}
}
