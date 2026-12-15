using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.GameContent.LeashedEntities;
using Terraria.Net;
using Terraria.Testing;

namespace Terraria.GameContent
{
	// Token: 0x020004FD RID: 1277
	public class LeashedEntity
	{
		// Token: 0x06002F1E RID: 12062 RVA: 0x005B5448 File Offset: 0x005B3648
		static LeashedEntity()
		{
			ActiveSections.SectionActivated += delegate(Point sectionCoordinates)
			{
				LeashedEntity.GetSection(sectionCoordinates).Activate();
			};
			RemoteClient.NetSectionActivated += LeashedEntity.SyncEntitiesInSection;
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x005B54B3 File Offset: 0x005B36B3
		internal static void AddGameplaySnapshotComponents()
		{
			StateSnapshot.Gameplay.AddCollection("LeashedEntity.BySection", LeashedEntity.BySection);
			StateSnapshot.Gameplay.AddCollection<LeashedEntity.SectionEntityList>("LeashedEntity.ActiveSectionList", LeashedEntity.ActiveSectionList);
			StateSnapshot.Gameplay.AddCollection<LeashedEntity>("LeashedEntity.ByWhoAmI", LeashedEntity.ByWhoAmI);
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06002F20 RID: 12064 RVA: 0x005B54F1 File Offset: 0x005B36F1
		// (set) Token: 0x06002F21 RID: 12065 RVA: 0x005B54F9 File Offset: 0x005B36F9
		public int Type { get; private set; }

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06002F22 RID: 12066 RVA: 0x005B5502 File Offset: 0x005B3702
		// (set) Token: 0x06002F23 RID: 12067 RVA: 0x005B550A File Offset: 0x005B370A
		public Point16 AnchorPosition { get; private set; }

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06002F24 RID: 12068 RVA: 0x005B5513 File Offset: 0x005B3713
		public Point SectionCoordinates
		{
			get
			{
				return new Point(Netplay.GetSectionX((int)this.AnchorPosition.X), Netplay.GetSectionY((int)this.AnchorPosition.Y));
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06002F25 RID: 12069 RVA: 0x005B553A File Offset: 0x005B373A
		// (set) Token: 0x06002F26 RID: 12070 RVA: 0x005B556B File Offset: 0x005B376B
		public Vector2 Center
		{
			get
			{
				return new Vector2(this.position.X + (float)(this.width / 2), this.position.Y + (float)(this.height / 2));
			}
			set
			{
				this.position = new Vector2(value.X - (float)(this.width / 2), value.Y - (float)(this.height / 2));
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06002F27 RID: 12071 RVA: 0x005B5598 File Offset: 0x005B3798
		// (set) Token: 0x06002F28 RID: 12072 RVA: 0x005B55AD File Offset: 0x005B37AD
		public Vector2 Size
		{
			get
			{
				return new Vector2((float)this.width, (float)this.height);
			}
			set
			{
				this.width = (int)value.X;
				this.height = (int)value.Y;
			}
		}

		// Token: 0x06002F29 RID: 12073 RVA: 0x005B55CC File Offset: 0x005B37CC
		public static void Clear(bool keepActiveSections = false)
		{
			Array.Clear(LeashedEntity.BySection, 0, LeashedEntity.BySection.Length);
			LeashedEntity.ByWhoAmI.Clear();
			LeashedEntity.ByWhoAmI.Capacity = 10000;
			LeashedEntity.ActiveSectionList.Clear();
			LeashedEntity.ActiveSectionList.Capacity = LeashedEntity.BySection.Length;
			if (keepActiveSections)
			{
				for (int i = 0; i < LeashedEntity.BySection.GetLength(0); i++)
				{
					for (int j = 0; j < LeashedEntity.BySection.GetLength(1); j++)
					{
						if (ActiveSections.IsSectionActive(new Point(i, j)))
						{
							LeashedEntity.GetSection(new Point(i, j)).Activate();
						}
					}
				}
			}
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x005B5674 File Offset: 0x005B3874
		public static void AddNewEntity(LeashedEntity e, Point16 anchorPos)
		{
			if (e == null)
			{
				return;
			}
			if (Main.netMode == 1)
			{
				Invariant.Assert(false, "AddNewEntity cannot be called on the client");
				return;
			}
			int num = LeashedEntity.ByWhoAmI.IndexOf(null);
			if (num < 0)
			{
				num = LeashedEntity.ByWhoAmI.Count;
				LeashedEntity.ByWhoAmI.Add(null);
			}
			LeashedEntity.AddNewEntity(e, anchorPos, num);
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x005B56C8 File Offset: 0x005B38C8
		private static void AddNewEntity(LeashedEntity e, Point16 anchorPos, int slot)
		{
			Invariant.Assert<LeashedEntity>(e.Type != 0, "Type not set for {0}", e);
			e.AnchorPosition = anchorPos;
			e.active = true;
			e.whoAmI = slot;
			LeashedEntity.ByWhoAmI[slot] = e;
			LeashedEntity.SectionEntityList section = LeashedEntity.GetSection(e.SectionCoordinates);
			section.Add(e);
			if (Main.netMode != 1 && section.active)
			{
				e.Spawn(true);
			}
			if (Main.netMode == 2)
			{
				LeashedEntity.NetModule.Sync(e, true, -1);
			}
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x005B5744 File Offset: 0x005B3944
		private static LeashedEntity.SectionEntityList GetSection(Point sectionCoordinates)
		{
			LeashedEntity.SectionEntityList sectionEntityList = LeashedEntity.BySection[sectionCoordinates.X, sectionCoordinates.Y];
			if (sectionEntityList == null)
			{
				sectionEntityList = (LeashedEntity.BySection[sectionCoordinates.X, sectionCoordinates.Y] = new LeashedEntity.SectionEntityList(sectionCoordinates));
			}
			return sectionEntityList;
		}

		// Token: 0x06002F2D RID: 12077 RVA: 0x005B578C File Offset: 0x005B398C
		private static void Remove(LeashedEntity e)
		{
			e.active = false;
			LeashedEntity.ByWhoAmI[e.whoAmI] = null;
			while (LeashedEntity.ByWhoAmI.Count > 0 && LeashedEntity.ByWhoAmI[LeashedEntity.ByWhoAmI.Count - 1] == null)
			{
				LeashedEntity.ByWhoAmI.RemoveAt(LeashedEntity.ByWhoAmI.Count - 1);
			}
			LeashedEntity.GetSection(e.SectionCoordinates).Remove(e);
			if (Main.netMode == 2)
			{
				LeashedEntity.NetModule.Remove(e.whoAmI);
			}
		}

		// Token: 0x06002F2E RID: 12078 RVA: 0x005B5812 File Offset: 0x005B3A12
		public static bool TryGet(int slot, out LeashedEntity entity)
		{
			entity = null;
			if (slot < 0 || slot >= LeashedEntity.ByWhoAmI.Count)
			{
				return false;
			}
			entity = LeashedEntity.ByWhoAmI[slot];
			return entity != null;
		}

		// Token: 0x06002F2F RID: 12079 RVA: 0x005B583C File Offset: 0x005B3A3C
		public static void UpdateEntities()
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			LeashedEntity.RecheckActiveSections();
			LeashedEntity._UpdateEntities();
			TimeLogger.UpdateLeashedEntities.AddTime(fromTimestamp);
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x005B5864 File Offset: 0x005B3A64
		private static void RecheckActiveSections()
		{
			int num = 0;
			for (int i = 0; i < LeashedEntity.ActiveSectionList.Count; i++)
			{
				LeashedEntity.SectionEntityList sectionEntityList = LeashedEntity.ActiveSectionList[i];
				Invariant.Assert(sectionEntityList.active, "Inactive section in ActiveSectionList");
				sectionEntityList.CompactIfNecesary();
				if (!ActiveSections.IsSectionActive(sectionEntityList.coordinates))
				{
					sectionEntityList.Deactivate();
				}
				else
				{
					LeashedEntity.ActiveSectionList[num++] = sectionEntityList;
				}
			}
			LeashedEntity.ActiveSectionList.RemoveRange(num, LeashedEntity.ActiveSectionList.Count - num);
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06002F31 RID: 12081 RVA: 0x005B58E8 File Offset: 0x005B3AE8
		public static Rectangle VisualCullingRect
		{
			get
			{
				Rectangle result = new Rectangle((int)Main.screenPosition.X, (int)Main.screenPosition.Y, Main.screenWidth, Main.screenHeight);
				result.Inflate(512, 512);
				return result;
			}
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x005B5930 File Offset: 0x005B3B30
		private static void _UpdateEntities()
		{
			foreach (LeashedEntity.SectionEntityList sectionEntityList in LeashedEntity.ActiveSectionList)
			{
				LeashedEntity[] list = sectionEntityList.list;
				int count = sectionEntityList.count;
				for (int i = 0; i < count; i++)
				{
					LeashedEntity leashedEntity = list[i];
					if (leashedEntity != null)
					{
						if (leashedEntity.active)
						{
							leashedEntity.Update();
							leashedEntity.StreamNetUpdates();
						}
						if (!leashedEntity.active)
						{
							LeashedEntity.Remove(leashedEntity);
						}
					}
				}
			}
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x005B59C4 File Offset: 0x005B3BC4
		private void StreamNetUpdates()
		{
			if (Main.netMode != 2)
			{
				return;
			}
			if (((ulong)Main.GameUpdateCount + (ulong)((long)this.whoAmI) & 1023UL) == 0UL)
			{
				LeashedEntity.NetModule.Sync(this, false, -1);
			}
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x005B59EE File Offset: 0x005B3BEE
		private static void SyncEntitiesInSection(int toClient, Point sectionCoordinates)
		{
			LeashedEntity.GetSection(sectionCoordinates).Sync(toClient);
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x005B59FC File Offset: 0x005B3BFC
		public static void DrawEntities()
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			Rectangle visualCullingRect = LeashedEntity.VisualCullingRect;
			foreach (LeashedEntity.SectionEntityList sectionEntityList in LeashedEntity.ActiveSectionList)
			{
				LeashedEntity[] list = sectionEntityList.list;
				int count = sectionEntityList.count;
				for (int i = 0; i < count; i++)
				{
					LeashedEntity leashedEntity = list[i];
					if (leashedEntity != null && visualCullingRect.Contains(leashedEntity.Center.ToPoint()))
					{
						leashedEntity.Draw();
					}
				}
			}
			TimeLogger.LeashedEntities.AddTime(fromTimestamp);
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x005B5AA4 File Offset: 0x005B3CA4
		public virtual LeashedEntity NewInstance()
		{
			LeashedEntity leashedEntity = (LeashedEntity)Activator.CreateInstance(base.GetType(), true);
			leashedEntity.Type = this.Type;
			return leashedEntity;
		}

		// Token: 0x06002F37 RID: 12087 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void Spawn(bool newlyAdded)
		{
		}

		// Token: 0x06002F38 RID: 12088 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void Despawn()
		{
		}

		// Token: 0x06002F39 RID: 12089 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void Update()
		{
		}

		// Token: 0x06002F3A RID: 12090 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void Draw()
		{
		}

		// Token: 0x06002F3B RID: 12091 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void NetSend(BinaryWriter writer, bool full)
		{
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void NetReceive(BinaryReader reader, bool full)
		{
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x005B5AC4 File Offset: 0x005B3CC4
		public bool NearbySectionsMissing(int fluff = 3)
		{
			if (Main.netMode != 1)
			{
				return false;
			}
			Point point = this.position.ToTileCoordinates().ClampedInWorld(fluff);
			return Main.tile[point.X - fluff, point.Y] == null || Main.tile[point.X + fluff, point.Y] == null || Main.tile[point.X, point.Y - fluff] == null || Main.tile[point.X, point.Y + fluff] == null;
		}

		// Token: 0x04005FCC RID: 24524
		private static readonly LeashedEntity.SectionEntityList[,] BySection = new LeashedEntity.SectionEntityList[Main.maxTilesX / 200 + 1, Main.maxTilesY / 150 + 1];

		// Token: 0x04005FCD RID: 24525
		private static readonly List<LeashedEntity.SectionEntityList> ActiveSectionList = new List<LeashedEntity.SectionEntityList>();

		// Token: 0x04005FCE RID: 24526
		private static readonly List<LeashedEntity> ByWhoAmI = new List<LeashedEntity>();

		// Token: 0x04005FCF RID: 24527
		private int sectionSlot;

		// Token: 0x04005FD0 RID: 24528
		public bool active;

		// Token: 0x04005FD1 RID: 24529
		public int whoAmI;

		// Token: 0x04005FD4 RID: 24532
		public Vector2 position;

		// Token: 0x04005FD5 RID: 24533
		public Vector2 velocity;

		// Token: 0x04005FD6 RID: 24534
		public int direction;

		// Token: 0x04005FD7 RID: 24535
		public int width;

		// Token: 0x04005FD8 RID: 24536
		public int height;

		// Token: 0x04005FD9 RID: 24537
		private const int StreamingRate = 1024;

		// Token: 0x020004FE RID: 1278
		public class NetModule : Terraria.Net.NetModule
		{
			// Token: 0x06002F3F RID: 12095 RVA: 0x005B5B58 File Offset: 0x005B3D58
			public override bool Deserialize(BinaryReader reader, int userId)
			{
				if (Main.netMode == 2)
				{
					return false;
				}
				LeashedEntity.NetModule.MessageType messageType = (LeashedEntity.NetModule.MessageType)reader.ReadByte();
				int slot = reader.Read7BitEncodedInt();
				switch (messageType)
				{
				case LeashedEntity.NetModule.MessageType.Remove:
					this.HandleRemove(slot);
					break;
				case LeashedEntity.NetModule.MessageType.FullSync:
					LeashedEntity.NetModule.HandleFullSync(slot, reader.Read7BitEncodedInt(), new Point16(reader.ReadInt16(), reader.ReadInt16()), reader);
					break;
				case LeashedEntity.NetModule.MessageType.PartialSync:
					LeashedEntity.NetModule.HandlePartialSync(slot, reader.Read7BitEncodedInt(), reader);
					break;
				default:
					return false;
				}
				return true;
			}

			// Token: 0x06002F40 RID: 12096 RVA: 0x005B5BCC File Offset: 0x005B3DCC
			public static void Remove(int slot)
			{
				NetPacket packet = Terraria.Net.NetModule.CreatePacket<LeashedEntity.NetModule>(65530);
				packet.Writer.Write(0);
				packet.Writer.Write7BitEncodedInt(slot);
				NetManager.Instance.Broadcast(packet, -1);
			}

			// Token: 0x06002F41 RID: 12097 RVA: 0x005B5C0C File Offset: 0x005B3E0C
			public static void Sync(LeashedEntity entity, bool full, int toClient = -1)
			{
				NetPacket packet = Terraria.Net.NetModule.CreatePacket<LeashedEntity.NetModule>(65530);
				packet.Writer.Write(full ? 1 : 2);
				packet.Writer.Write7BitEncodedInt(entity.whoAmI);
				packet.Writer.Write7BitEncodedInt(entity.Type);
				if (full)
				{
					packet.Writer.Write(entity.AnchorPosition.X);
					packet.Writer.Write(entity.AnchorPosition.Y);
				}
				entity.NetSend(packet.Writer, full);
				if (toClient >= 0)
				{
					NetManager.Instance.SendToClient(packet, toClient);
					return;
				}
				NetManager.Instance.Broadcast(packet, (int i) => Netplay.Clients[i].IsSectionActive(entity.SectionCoordinates), -1);
			}

			// Token: 0x06002F42 RID: 12098 RVA: 0x005B5CEC File Offset: 0x005B3EEC
			private void HandleRemove(int slot)
			{
				LeashedEntity e;
				if (LeashedEntity.TryGet(slot, out e))
				{
					LeashedEntity.Remove(e);
				}
			}

			// Token: 0x06002F43 RID: 12099 RVA: 0x005B5D0C File Offset: 0x005B3F0C
			private static void HandleFullSync(int slot, int type, Point16 anchorPos, BinaryReader reader)
			{
				while (slot >= LeashedEntity.ByWhoAmI.Count)
				{
					LeashedEntity.ByWhoAmI.Add(null);
				}
				LeashedEntity leashedEntity = LeashedEntity.ByWhoAmI[slot];
				if (leashedEntity == null)
				{
					leashedEntity = LeashedEntity.Registry.Get(type).NewInstance();
					LeashedEntity.AddNewEntity(leashedEntity, anchorPos, slot);
				}
				else if (leashedEntity.Type != type || leashedEntity.AnchorPosition != anchorPos)
				{
					throw new Exception(string.Concat(new object[]
					{
						"LeashedEntity type mismatch for full sync. Slot: ",
						slot,
						" Existing: ",
						leashedEntity.Type,
						" @ ",
						leashedEntity.AnchorPosition,
						" New: ",
						type,
						" @ ",
						anchorPos
					}));
				}
				leashedEntity.NetReceive(reader, true);
			}

			// Token: 0x06002F44 RID: 12100 RVA: 0x005B5DEC File Offset: 0x005B3FEC
			private static void HandlePartialSync(int slot, int type, BinaryReader reader)
			{
				LeashedEntity leashedEntity = LeashedEntity.ByWhoAmI[slot];
				if (leashedEntity.Type != type)
				{
					throw new Exception(string.Concat(new object[]
					{
						"LeashedEntity type mismatch for full sync. Slot: ",
						slot,
						" Existing: ",
						leashedEntity.Type,
						" Synced: ",
						type
					}));
				}
				leashedEntity.NetReceive(reader, false);
			}

			// Token: 0x020004FF RID: 1279
			private enum MessageType
			{
				// Token: 0x04005FDB RID: 24539
				Remove,
				// Token: 0x04005FDC RID: 24540
				FullSync,
				// Token: 0x04005FDD RID: 24541
				PartialSync
			}
		}

		// Token: 0x02000501 RID: 1281
		public class Registry
		{
			// Token: 0x06002F48 RID: 12104 RVA: 0x005B5E78 File Offset: 0x005B4078
			public static void RegisterAll()
			{
				LeashedEntity.Registry.Prototypes.Add(null);
				LeashedKite.Prototype = LeashedEntity.Registry.Register<LeashedKite>();
				LeashedEntity.Registry.Register(WalkerLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(AquaticWalkerLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(CrawlerLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(SnailLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(TurtleLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(RunnerLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(FlyerLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(NormalButterflyLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(EmpressButterflyLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(HellButterflyLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(FireflyLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(ShimmerFlyLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(DragonflyLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(CrawlingFlyLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(BirdLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(WaterfowlLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(FishLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(FairyLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(JumperLeashedCritter.Prototype);
				LeashedEntity.Registry.Register(WaterStriderLeashedCritter.Prototype);
			}

			// Token: 0x06002F49 RID: 12105 RVA: 0x005B5F62 File Offset: 0x005B4162
			public static void Register(LeashedEntity prototype)
			{
				prototype.Type = LeashedEntity.Registry.Prototypes.Count;
				LeashedEntity.Registry.Prototypes.Add(prototype);
			}

			// Token: 0x06002F4A RID: 12106 RVA: 0x005B5F80 File Offset: 0x005B4180
			public static T Register<T>() where T : LeashedEntity, new()
			{
				T t = Activator.CreateInstance<T>();
				t.Type = LeashedEntity.Registry.Prototypes.Count;
				T t2 = t;
				LeashedEntity.Registry.Prototypes.Add(t2);
				return t2;
			}

			// Token: 0x06002F4B RID: 12107 RVA: 0x005B5FB9 File Offset: 0x005B41B9
			public static LeashedEntity Get(int type)
			{
				return LeashedEntity.Registry.Prototypes[type];
			}

			// Token: 0x04005FDF RID: 24543
			private static readonly List<LeashedEntity> Prototypes = new List<LeashedEntity>();
		}

		// Token: 0x02000502 RID: 1282
		private class SectionEntityList
		{
			// Token: 0x06002F4E RID: 12110 RVA: 0x005B5FD2 File Offset: 0x005B41D2
			public SectionEntityList(Point coordinates)
			{
				this.coordinates = coordinates;
			}

			// Token: 0x06002F4F RID: 12111 RVA: 0x005B5FF0 File Offset: 0x005B41F0
			public void Add(LeashedEntity e)
			{
				if (this.count == this.list.Length)
				{
					Array.Resize<LeashedEntity>(ref this.list, this.list.Length * 2);
				}
				e.sectionSlot = this.count;
				LeashedEntity[] array = this.list;
				int num = this.count;
				this.count = num + 1;
				array[num] = e;
			}

			// Token: 0x06002F50 RID: 12112 RVA: 0x005B6047 File Offset: 0x005B4247
			public void Remove(LeashedEntity e)
			{
				Invariant.Assert(this.list[e.sectionSlot] == e, "LeashedEntity.Remove, entity not in sectionSlot");
				this.list[e.sectionSlot] = null;
				this.emptySlots++;
			}

			// Token: 0x06002F51 RID: 12113 RVA: 0x005B6080 File Offset: 0x005B4280
			public void CompactIfNecesary()
			{
				if (this.emptySlots < this.count / 2)
				{
					return;
				}
				int num = 0;
				for (int i = 0; i < this.count; i++)
				{
					LeashedEntity leashedEntity = this.list[i];
					if (leashedEntity != null)
					{
						leashedEntity.sectionSlot = num;
						this.list[num++] = leashedEntity;
					}
				}
				Array.Clear(this.list, num, this.count - num);
				this.count = num;
				this.emptySlots = 0;
			}

			// Token: 0x06002F52 RID: 12114 RVA: 0x005B60F4 File Offset: 0x005B42F4
			public void Activate()
			{
				if (this.active)
				{
					return;
				}
				this.active = true;
				if (Main.netMode != 1)
				{
					foreach (LeashedEntity leashedEntity in this.list)
					{
						if (leashedEntity != null && leashedEntity.active)
						{
							leashedEntity.Spawn(false);
						}
					}
				}
				LeashedEntity.ActiveSectionList.Add(this);
			}

			// Token: 0x06002F53 RID: 12115 RVA: 0x005B6150 File Offset: 0x005B4350
			public void Deactivate()
			{
				this.active = false;
				if (Main.netMode != 1)
				{
					foreach (LeashedEntity leashedEntity in this.list)
					{
						if (leashedEntity != null && leashedEntity.active)
						{
							leashedEntity.Despawn();
						}
					}
				}
			}

			// Token: 0x06002F54 RID: 12116 RVA: 0x005B6198 File Offset: 0x005B4398
			public void Sync(int toClient)
			{
				Invariant.Assert(this.active, "Syncing an inactive section. Entities may not have spawned");
				foreach (LeashedEntity leashedEntity in this.list)
				{
					if (leashedEntity != null)
					{
						LeashedEntity.NetModule.Sync(leashedEntity, true, toClient);
					}
				}
			}

			// Token: 0x04005FE0 RID: 24544
			public readonly Point coordinates;

			// Token: 0x04005FE1 RID: 24545
			public bool active;

			// Token: 0x04005FE2 RID: 24546
			public LeashedEntity[] list = new LeashedEntity[32];

			// Token: 0x04005FE3 RID: 24547
			public int count;

			// Token: 0x04005FE4 RID: 24548
			private int emptySlots;
		}
	}
}
