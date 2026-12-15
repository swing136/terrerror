using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008E2 RID: 2274
	public class WindGrid
	{
		// Token: 0x060046E8 RID: 18152 RVA: 0x0067EFCF File Offset: 0x0067D1CF
		public void SetSize(int targetWidth, int targetHeight)
		{
			this._width = Math.Max(this._width, targetWidth);
			this._height = Math.Max(this._height, targetHeight);
			this.ResizeGrid();
		}

		// Token: 0x060046E9 RID: 18153 RVA: 0x0067EFFB File Offset: 0x0067D1FB
		public void Update()
		{
			this._gameTime++;
			if (Main.SettingsEnabled_TilesSwayInWind)
			{
				this.ScanPlayers();
			}
		}

		// Token: 0x060046EA RID: 18154 RVA: 0x0067F018 File Offset: 0x0067D218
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

		// Token: 0x060046EB RID: 18155 RVA: 0x0067F078 File Offset: 0x0067D278
		private void ResizeGrid()
		{
			if (this._width <= this._grid.GetLength(0) && this._height <= this._grid.GetLength(1))
			{
				return;
			}
			this._grid = new WindGrid.WindCoord[this._width, this._height];
		}

		// Token: 0x060046EC RID: 18156 RVA: 0x0067F0C8 File Offset: 0x0067D2C8
		private void SetWindTime(int tileX, int tileY, int directionX, int directionY)
		{
			int num = tileX % this._width;
			int num2 = tileY % this._height;
			this._grid[num, num2].Time = this._gameTime;
			this._grid[num, num2].DirectionX = directionX;
			this._grid[num, num2].DirectionY = directionY;
		}

		// Token: 0x060046ED RID: 18157 RVA: 0x0067F128 File Offset: 0x0067D328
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

		// Token: 0x060046EE RID: 18158 RVA: 0x0067F168 File Offset: 0x0067D368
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

		// Token: 0x040070D9 RID: 28889
		private WindGrid.WindCoord[,] _grid = new WindGrid.WindCoord[1, 1];

		// Token: 0x040070DA RID: 28890
		private int _width = 1;

		// Token: 0x040070DB RID: 28891
		private int _height = 1;

		// Token: 0x040070DC RID: 28892
		private int _gameTime;

		// Token: 0x020008E3 RID: 2275
		private struct WindCoord
		{
			// Token: 0x040070DD RID: 28893
			public int Time;

			// Token: 0x040070DE RID: 28894
			public int DirectionX;

			// Token: 0x040070DF RID: 28895
			public int DirectionY;
		}
	}
}
