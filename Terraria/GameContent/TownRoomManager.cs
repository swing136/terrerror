using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Terraria.GameContent
{
	// Token: 0x020005A0 RID: 1440
	public class TownRoomManager
	{
		// Token: 0x06003277 RID: 12919 RVA: 0x005CED73 File Offset: 0x005CCF73
		public void AddOccupantsToList(int x, int y, List<int> occupantsList)
		{
			this.AddOccupantsToList(new Point(x, y), occupantsList);
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x005CED84 File Offset: 0x005CCF84
		public void AddOccupantsToList(Point tilePosition, List<int> occupants)
		{
			foreach (Tuple<int, Point> tuple in this._roomLocationPairs)
			{
				if (tuple.Item2 == tilePosition)
				{
					occupants.Add(tuple.Item1);
				}
			}
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x005CEDEC File Offset: 0x005CCFEC
		public bool HasRoomQuick(int npcID)
		{
			return this._hasRoom[npcID];
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x005CEDF8 File Offset: 0x005CCFF8
		public bool HasRoom(int npcID, out Point roomPosition)
		{
			if (!this._hasRoom[npcID])
			{
				roomPosition = new Point(0, 0);
				return false;
			}
			foreach (Tuple<int, Point> tuple in this._roomLocationPairs)
			{
				if (tuple.Item1 == npcID)
				{
					roomPosition = tuple.Item2;
					return true;
				}
			}
			roomPosition = new Point(0, 0);
			return false;
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x005CEE88 File Offset: 0x005CD088
		public void SetRoom(int npcID, int x, int y)
		{
			this._hasRoom[npcID] = true;
			this.SetRoom(npcID, new Point(x, y));
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x005CEEA4 File Offset: 0x005CD0A4
		public void SetRoom(int npcID, Point pt)
		{
			object entityCreationLock = TownRoomManager.EntityCreationLock;
			lock (entityCreationLock)
			{
				this._roomLocationPairs.RemoveAll((Tuple<int, Point> x) => x.Item1 == npcID);
				this._roomLocationPairs.Add(Tuple.Create<int, Point>(npcID, pt));
			}
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x005CEF1C File Offset: 0x005CD11C
		public void KickOut(NPC n)
		{
			this.KickOut(n.type);
			this._hasRoom[n.type] = false;
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x005CEF38 File Offset: 0x005CD138
		public void KickOut(int npcType)
		{
			object entityCreationLock = TownRoomManager.EntityCreationLock;
			lock (entityCreationLock)
			{
				this._roomLocationPairs.RemoveAll((Tuple<int, Point> x) => x.Item1 == npcType);
			}
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x005CEF98 File Offset: 0x005CD198
		public void DisplayRooms()
		{
			foreach (Tuple<int, Point> tuple in this._roomLocationPairs)
			{
				Dust.QuickDust(tuple.Item2, Main.hslToRgb((float)tuple.Item1 * 0.05f % 1f, 1f, 0.5f, byte.MaxValue));
			}
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x005CF018 File Offset: 0x005CD218
		public void Save(BinaryWriter writer)
		{
			object entityCreationLock = TownRoomManager.EntityCreationLock;
			lock (entityCreationLock)
			{
				writer.Write(this._roomLocationPairs.Count);
				foreach (Tuple<int, Point> tuple in this._roomLocationPairs)
				{
					writer.Write(tuple.Item1);
					writer.Write(tuple.Item2.X);
					writer.Write(tuple.Item2.Y);
				}
			}
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x005CF0CC File Offset: 0x005CD2CC
		public void Load(BinaryReader reader)
		{
			this.Clear();
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				int num2 = reader.ReadInt32();
				Point item = new Point(reader.ReadInt32(), reader.ReadInt32());
				this._roomLocationPairs.Add(Tuple.Create<int, Point>(num2, item));
				this._hasRoom[num2] = true;
			}
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x005CF128 File Offset: 0x005CD328
		public void Clear()
		{
			this._roomLocationPairs.Clear();
			for (int i = 0; i < this._hasRoom.Length; i++)
			{
				this._hasRoom[i] = false;
			}
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x005CF15C File Offset: 0x005CD35C
		public byte GetHouseholdStatus(NPC n)
		{
			byte result = 0;
			if (n.homeless)
			{
				result = 1;
			}
			else if (this.HasRoomQuick(n.type))
			{
				result = 2;
			}
			return result;
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x005CF188 File Offset: 0x005CD388
		public bool CanNPCsLiveWithEachOther(int npc1ByType, NPC npc2)
		{
			NPC npc3;
			return !ContentSamples.NpcsByNetId.TryGetValue(npc1ByType, out npc3) || this.CanNPCsLiveWithEachOther(npc3, npc2);
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x005CF1AE File Offset: 0x005CD3AE
		public bool CanNPCsLiveWithEachOther(NPC npc1, NPC npc2)
		{
			return npc1.housingCategory != npc2.housingCategory;
		}

		// Token: 0x06003286 RID: 12934 RVA: 0x005CF1C1 File Offset: 0x005CD3C1
		public bool CanNPCsLiveWithEachOther_ShopHelper(NPC npc1, NPC npc2)
		{
			return this.CanNPCsLiveWithEachOther(npc1, npc2);
		}

		// Token: 0x040061FA RID: 25082
		public static object EntityCreationLock = new object();

		// Token: 0x040061FB RID: 25083
		private List<Tuple<int, Point>> _roomLocationPairs = new List<Tuple<int, Point>>();

		// Token: 0x040061FC RID: 25084
		private bool[] _hasRoom = new bool[(int)NPCID.Count];
	}
}
