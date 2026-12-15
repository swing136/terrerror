using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.WorldBuilding;

namespace Terraria.Map
{
	// Token: 0x02000394 RID: 916
	public class MapUpdateQueue
	{
		// Token: 0x06002938 RID: 10552 RVA: 0x0055EBC0 File Offset: 0x0055CDC0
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

		// Token: 0x06002939 RID: 10553 RVA: 0x0055EC60 File Offset: 0x0055CE60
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

		// Token: 0x0600293A RID: 10554 RVA: 0x0055ED0C File Offset: 0x0055CF0C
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

		// Token: 0x0600293B RID: 10555 RVA: 0x0055ED60 File Offset: 0x0055CF60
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

		// Token: 0x0600293C RID: 10556 RVA: 0x0055EDFC File Offset: 0x0055CFFC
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

		// Token: 0x04002090 RID: 8336
		private const int MAX_QUEUED_UPDATES = 262144;

		// Token: 0x04002091 RID: 8337
		private static List<Rectangle> _areaUpdateQueue = new List<Rectangle>();

		// Token: 0x04002092 RID: 8338
		private static Point16[] _updateQueue = new Point16[1024];

		// Token: 0x04002093 RID: 8339
		private static int _updateCount = 0;

		// Token: 0x04002094 RID: 8340
		private static readonly object _lock = new object();
	}
}
