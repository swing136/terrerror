using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.WorldBuilding;

namespace Terraria.Map
{
	// Token: 0x02000379 RID: 889
	public class MapUpdateQueue
	{
		// Token: 0x06002753 RID: 10067 RVA: 0x00543378 File Offset: 0x00541578
		public static void Add(Rectangle area)
		{
			if (Main.dedServ || WorldGen.generatingWorld || !Main.mapEnabled)
			{
				return;
			}
			area = WorldUtils.ClampToWorld(area, 0);
			object @lock = MapUpdateQueue._lock;
			lock (@lock)
			{
				MapUpdateQueue._areaUpdateQueue.Add(area);
				for (int i = area.Left; i < area.Right; i++)
				{
					for (int j = area.Top; j < area.Bottom; j++)
					{
						Main.Map.QueueUpdate(i, j);
					}
				}
			}
		}

		// Token: 0x06002754 RID: 10068 RVA: 0x00543418 File Offset: 0x00541618
		public static void Add(int x, int y)
		{
			if (Main.dedServ || WorldGen.generatingWorld || !Main.mapEnabled)
			{
				return;
			}
			if (!Main.Map.QueueUpdate(x, y))
			{
				return;
			}
			object @lock = MapUpdateQueue._lock;
			lock (@lock)
			{
				if (MapUpdateQueue._updateCount == MapUpdateQueue._updateQueue.Length)
				{
					if (MapUpdateQueue._updateCount >= 262144)
					{
						return;
					}
					Array.Resize<Point16>(ref MapUpdateQueue._updateQueue, MapUpdateQueue._updateCount * 2);
				}
				MapUpdateQueue._updateQueue[MapUpdateQueue._updateCount++] = new Point16(x, y);
			}
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x005434C4 File Offset: 0x005416C4
		public static void Update()
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			object @lock = MapUpdateQueue._lock;
			lock (@lock)
			{
				MapUpdateQueue.UpdateTiles();
				MapUpdateQueue.UpdateAreas();
			}
			TimeLogger.MapChanges.AddTime(fromTimestamp);
		}

		// Token: 0x06002756 RID: 10070 RVA: 0x00543518 File Offset: 0x00541718
		private static void UpdateAreas()
		{
			foreach (Rectangle rectangle in MapUpdateQueue._areaUpdateQueue)
			{
				for (int i = rectangle.Left; i < rectangle.Right; i++)
				{
					for (int j = rectangle.Top; j < rectangle.Bottom; j++)
					{
						if (Main.Map.UpdateType(i, j))
						{
							MapRenderer.QueueChange(i, j);
						}
					}
				}
			}
			MapUpdateQueue._areaUpdateQueue.Clear();
		}

		// Token: 0x06002757 RID: 10071 RVA: 0x005435B4 File Offset: 0x005417B4
		private static void UpdateTiles()
		{
			for (int i = 0; i < MapUpdateQueue._updateCount; i++)
			{
				Point16 point = MapUpdateQueue._updateQueue[i];
				if (Main.Map.UpdateType((int)point.X, (int)point.Y))
				{
					MapRenderer.QueueChange((int)point.X, (int)point.Y);
				}
			}
			MapUpdateQueue._updateCount = 0;
		}

		// Token: 0x04001F40 RID: 8000
		private const int MAX_QUEUED_UPDATES = 262144;

		// Token: 0x04001F41 RID: 8001
		private static List<Rectangle> _areaUpdateQueue = new List<Rectangle>();

		// Token: 0x04001F42 RID: 8002
		private static Point16[] _updateQueue = new Point16[1024];

		// Token: 0x04001F43 RID: 8003
		private static int _updateCount = 0;

		// Token: 0x04001F44 RID: 8004
		private static readonly object _lock = new object();
	}
}
