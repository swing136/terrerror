using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x020005A5 RID: 1445
	public class PressurePlateHelper
	{
		// Token: 0x0600328E RID: 12942 RVA: 0x005CF668 File Offset: 0x005CD868
		public static void Update()
		{
			if (Main.netMode == 1)
			{
				return;
			}
			if (!PressurePlateHelper.NeedsFirstUpdate)
			{
				return;
			}
			foreach (Point location in PressurePlateHelper.PressurePlatesPressed.Keys)
			{
				PressurePlateHelper.PokeLocation(location);
			}
			PressurePlateHelper.PressurePlatesPressed.Clear();
			PressurePlateHelper.NeedsFirstUpdate = false;
		}

		// Token: 0x0600328F RID: 12943 RVA: 0x005CF6E0 File Offset: 0x005CD8E0
		public static void Reset()
		{
			PressurePlateHelper.PressurePlatesPressed.Clear();
			for (int i = 0; i < PressurePlateHelper.PlayerLastPosition.Length; i++)
			{
				PressurePlateHelper.PlayerLastPosition[i] = Vector2.Zero;
			}
		}

		// Token: 0x06003290 RID: 12944 RVA: 0x005CF71C File Offset: 0x005CD91C
		public static void ResetPlayer(int player)
		{
			Point[] array = PressurePlateHelper.PressurePlatesPressed.Keys.ToArray<Point>();
			for (int i = 0; i < array.Length; i++)
			{
				PressurePlateHelper.MoveAwayFrom(array[i], player);
			}
		}

		// Token: 0x06003291 RID: 12945 RVA: 0x005CF754 File Offset: 0x005CD954
		public static void UpdatePlayerPosition(Player player)
		{
			Point point = new Point(1, 1);
			Vector2 value = point.ToVector2();
			List<Point> tilesIn = Collision.GetTilesIn(PressurePlateHelper.PlayerLastPosition[player.whoAmI] + value, PressurePlateHelper.PlayerLastPosition[player.whoAmI] + player.Size - value);
			List<Point> tilesIn2 = Collision.GetTilesIn(player.TopLeft + value, player.BottomRight - value);
			Rectangle hitbox = player.Hitbox;
			hitbox.Inflate(-point.X, -point.Y);
			Rectangle hitbox2 = player.Hitbox;
			hitbox2.X = (int)PressurePlateHelper.PlayerLastPosition[player.whoAmI].X;
			hitbox2.Y = (int)PressurePlateHelper.PlayerLastPosition[player.whoAmI].Y;
			hitbox2.Inflate(-point.X, -point.Y);
			for (int i = 0; i < tilesIn.Count; i++)
			{
				Point point2 = tilesIn[i];
				Tile tile = Main.tile[point2.X, point2.Y];
				if (tile.active() && tile.type == 428)
				{
					PressurePlateHelper.pressurePlateBounds.X = point2.X * 16;
					PressurePlateHelper.pressurePlateBounds.Y = point2.Y * 16 + 16 - PressurePlateHelper.pressurePlateBounds.Height;
					if (!hitbox.Intersects(PressurePlateHelper.pressurePlateBounds) && !tilesIn2.Contains(point2))
					{
						PressurePlateHelper.MoveAwayFrom(point2, player.whoAmI);
					}
				}
			}
			for (int j = 0; j < tilesIn2.Count; j++)
			{
				Point point3 = tilesIn2[j];
				Tile tile2 = Main.tile[point3.X, point3.Y];
				if (tile2.active() && tile2.type == 428)
				{
					PressurePlateHelper.pressurePlateBounds.X = point3.X * 16;
					PressurePlateHelper.pressurePlateBounds.Y = point3.Y * 16 + 16 - PressurePlateHelper.pressurePlateBounds.Height;
					if (hitbox.Intersects(PressurePlateHelper.pressurePlateBounds) && (!tilesIn.Contains(point3) || !hitbox2.Intersects(PressurePlateHelper.pressurePlateBounds)))
					{
						PressurePlateHelper.MoveInto(point3, player.whoAmI);
					}
				}
			}
			PressurePlateHelper.PlayerLastPosition[player.whoAmI] = player.position;
		}

		// Token: 0x06003292 RID: 12946 RVA: 0x005CF9C8 File Offset: 0x005CDBC8
		public static void DestroyPlate(Point location)
		{
			bool[] array;
			if (PressurePlateHelper.PressurePlatesPressed.TryGetValue(location, out array))
			{
				PressurePlateHelper.PressurePlatesPressed.Remove(location);
				PressurePlateHelper.PokeLocation(location);
			}
		}

		// Token: 0x06003293 RID: 12947 RVA: 0x005CF9F6 File Offset: 0x005CDBF6
		private static void UpdatePlatePosition(Point location, int player, bool onIt)
		{
			if (onIt)
			{
				PressurePlateHelper.MoveInto(location, player);
				return;
			}
			PressurePlateHelper.MoveAwayFrom(location, player);
		}

		// Token: 0x06003294 RID: 12948 RVA: 0x005CFA0C File Offset: 0x005CDC0C
		private static void MoveInto(Point location, int player)
		{
			bool[] array;
			if (PressurePlateHelper.PressurePlatesPressed.TryGetValue(location, out array))
			{
				array[player] = true;
				return;
			}
			object entityCreationLock = PressurePlateHelper.EntityCreationLock;
			lock (entityCreationLock)
			{
				PressurePlateHelper.PressurePlatesPressed[location] = new bool[255];
			}
			PressurePlateHelper.PressurePlatesPressed[location][player] = true;
			PressurePlateHelper.PokeLocation(location);
		}

		// Token: 0x06003295 RID: 12949 RVA: 0x005CFA84 File Offset: 0x005CDC84
		private static void MoveAwayFrom(Point location, int player)
		{
			bool[] array;
			if (PressurePlateHelper.PressurePlatesPressed.TryGetValue(location, out array))
			{
				array[player] = false;
				bool flag = false;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i])
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					object entityCreationLock = PressurePlateHelper.EntityCreationLock;
					lock (entityCreationLock)
					{
						PressurePlateHelper.PressurePlatesPressed.Remove(location);
					}
					PressurePlateHelper.PokeLocation(location);
				}
			}
		}

		// Token: 0x06003296 RID: 12950 RVA: 0x005CFB00 File Offset: 0x005CDD00
		private static void PokeLocation(Point location)
		{
			if (Main.netMode != 1)
			{
				Wiring.blockPlayerTeleportationForOneIteration = true;
				Wiring.HitSwitch(location.X, location.Y);
				NetMessage.SendData(59, -1, -1, null, location.X, (float)location.Y, 0f, 0f, 0, 0, 0);
			}
		}

		// Token: 0x0400632B RID: 25387
		public static object EntityCreationLock = new object();

		// Token: 0x0400632C RID: 25388
		public static Dictionary<Point, bool[]> PressurePlatesPressed = new Dictionary<Point, bool[]>();

		// Token: 0x0400632D RID: 25389
		public static bool NeedsFirstUpdate;

		// Token: 0x0400632E RID: 25390
		private static Vector2[] PlayerLastPosition = new Vector2[255];

		// Token: 0x0400632F RID: 25391
		private static Rectangle pressurePlateBounds = new Rectangle(0, 0, 16, 10);
	}
}
