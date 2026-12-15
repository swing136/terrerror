using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Terraria.GameContent
{
	// Token: 0x02000593 RID: 1427
	public class TownRoomManager
	{
		// Token: 0x0600326B RID: 12907 RVA: 0x005CD634 File Offset: 0x005CB834
		public void AddOccupantsToList(int x, int y, List<int> occupantsList)
		{
			this.AddOccupantsToList(new Point(x, y), occupantsList);
		}

		// Token: 0x0600326C RID: 12908 RVA: 0x005CD644 File Offset: 0x005CB844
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

		// Token: 0x0600326D RID: 12909 RVA: 0x005CD6AC File Offset: 0x005CB8AC
		public bool HasRoomQuick(int npcID)
		{
			return this._hasRoom[npcID];
		}

		// Token: 0x0600326E RID: 12910 RVA: 0x005CD6B8 File Offset: 0x005CB8B8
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

		// Token: 0x0600326F RID: 12911 RVA: 0x005CD748 File Offset: 0x005CB948
		public void SetRoom(int npcID, int x, int y)
		{
			this._hasRoom[npcID] = true;
			this.SetRoom(npcID, new Point(x, y));
		}

		// Token: 0x06003270 RID: 12912 RVA: 0x005CD764 File Offset: 0x005CB964
		public void SetRoom(int npcID, Point pt)
		{
			object entityCreationLock = TownRoomManager.EntityCreationLock;
			lock (entityCreationLock)
			{
				this._roomLocationPairs.RemoveAll((Tuple<int, Point> x) => x.Item1 == npcID);
				this._roomLocationPairs.Add(Tuple.Create<int, Point>(npcID, pt));
			}
		}

		// Token: 0x06003271 RID: 12913 RVA: 0x005CD7DC File Offset: 0x005CB9DC
		public void KickOut(NPC n)
		{
			this.KickOut(n.type);
			this._hasRoom[n.type] = false;
		}

		// Token: 0x06003272 RID: 12914 RVA: 0x005CD7F8 File Offset: 0x005CB9F8
		public void KickOut(int npcType)
		{
			object entityCreationLock = TownRoomManager.EntityCreationLock;
			lock (entityCreationLock)
			{
				this._roomLocationPairs.RemoveAll((Tuple<int, Point> x) => x.Item1 == npcType);
			}
		}

		// Token: 0x06003273 RID: 12915 RVA: 0x005CD858 File Offset: 0x005CBA58
		public void DisplayRooms()
		{
			foreach (Tuple<int, Point> tuple in this._roomLocationPairs)
			{
				Dust.QuickDust(tuple.Item2, Main.hslToRgb((float)tuple.Item1 * 0.05f % 1f, 1f, 0.5f, byte.MaxValue));
			}
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x005CD8D8 File Offset: 0x005CBAD8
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

		// Token: 0x06003275 RID: 12917 RVA: 0x005CD98C File Offset: 0x005CBB8C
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

		// Token: 0x06003276 RID: 12918 RVA: 0x005CD9E8 File Offset: 0x005CBBE8
		public void Clear()
		{
			this._roomLocationPairs.Clear();
			for (int i = 0; i < this._hasRoom.Length; i++)
			{
				this._hasRoom[i] = false;
			}
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x005CDA1C File Offset: 0x005CBC1C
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

		// Token: 0x06003278 RID: 12920 RVA: 0x005CDA48 File Offset: 0x005CBC48
		public bool CanNPCsLiveWithEachOther(int npc1ByType, NPC npc2)
		{
			NPC npc3;
			return !ContentSamples.NpcsByNetId.TryGetValue(npc1ByType, out npc3) || this.CanNPCsLiveWithEachOther(npc3, npc2);
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x005CDA6E File Offset: 0x005CBC6E
		public bool CanNPCsLiveWithEachOther(NPC npc1, NPC npc2)
		{
			return npc1.housingCategory != npc2.housingCategory;
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x005CDA81 File Offset: 0x005CBC81
		public bool CanNPCsLiveWithEachOther_ShopHelper(NPC npc1, NPC npc2)
		{
			return this.CanNPCsLiveWithEachOther(npc1, npc2);
		}

		// Token: 0x040062BE RID: 25278
		public static object EntityCreationLock = new object();

		// Token: 0x040062BF RID: 25279
		private List<Tuple<int, Point>> _roomLocationPairs = new List<Tuple<int, Point>>();

		// Token: 0x040062C0 RID: 25280
		private bool[] _hasRoom = new bool[(int)NPCID.Count];
	}
}
