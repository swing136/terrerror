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
	// Token: 0x0200050B RID: 1291
	public class LeashedEntity
	{
		// Token: 0x06002F79 RID: 12153 RVA: 0x005B559C File Offset: 0x005B379C
		static LeashedEntity()
		{
			ActiveSections.SectionActivated += delegate(Point sectionCoordinates)
			{
				LeashedEntity.GetSection(sectionCoordinates).Activate();
			};
			RemoteClient.NetSectionActivated += LeashedEntity.SyncEntitiesInSection;
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x005B5607 File Offset: 0x005B3807
		internal static void AddGameplaySnapshotComponents()
		{
			StateSnapshot.Gameplay.AddCollection("LeashedEntity.BySection", LeashedEntity.BySection);
			StateSnapshot.Gameplay.AddCollection<LeashedEntity.SectionEntityList>("LeashedEntity.ActiveSectionList", LeashedEntity.ActiveSectionList);
			StateSnapshot.Gameplay.AddCollection<LeashedEntity>("LeashedEntity.ByWhoAmI", LeashedEntity.ByWhoAmI);
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06002F7B RID: 12155 RVA: 0x005B5645 File Offset: 0x005B3845
		// (set) Token: 0x06002F7C RID: 12156 RVA: 0x005B564D File Offset: 0x005B384D
		public int Type { get; private set; }

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06002F7D RID: 12157 RVA: 0x005B5656 File Offset: 0x005B3856
		// (set) Token: 0x06002F7E RID: 12158 RVA: 0x005B565E File Offset: 0x005B385E
		public Point16 AnchorPosition { get; private set; }

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06002F7F RID: 12159 RVA: 0x005B5667 File Offset: 0x005B3867
		public Point SectionCoordinates
		{
			get
			{
				return new Point(Netplay.GetSectionX((int)this.AnchorPosition.X), Netplay.GetSectionY((int)this.AnchorPosition.Y));
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06002F80 RID: 12160 RVA: 0x005B568E File Offset: 0x005B388E
		// (set) Token: 0x06002F81 RID: 12161 RVA: 0x005B56BF File Offset: 0x005B38BF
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

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06002F82 RID: 12162 RVA: 0x005B56EC File Offset: 0x005B38EC
		// (set) Token: 0x06002F83 RID: 12163 RVA: 0x005B5701 File Offset: 0x005B3901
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

		// Token: 0x06002F84 RID: 12164 RVA: 0x005B5720 File Offset: 0x005B3920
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

		// Token: 0x06002F85 RID: 12165 RVA: 0x005B57C8 File Offset: 0x005B39C8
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

		// Token: 0x06002F86 RID: 12166 RVA: 0x005B581C File Offset: 0x005B3A1C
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

		// Token: 0x06002F87 RID: 12167 RVA: 0x005B5898 File Offset: 0x005B3A98
		private static LeashedEntity.SectionEntityList GetSection(Point sectionCoordinates)
		{
			LeashedEntity.SectionEntityList sectionEntityList = LeashedEntity.BySection[sectionCoordinates.X, sectionCoordinates.Y];
			if (sectionEntityList == null)
			{
				sectionEntityList = (LeashedEntity.BySection[sectionCoordinates.X, sectionCoordinates.Y] = new LeashedEntity.SectionEntityList(sectionCoordinates));
			}
			return sectionEntityList;
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x005B58E0 File Offset: 0x005B3AE0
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

		// Token: 0x06002F89 RID: 12169 RVA: 0x005B5966 File Offset: 0x005B3B66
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

		// Token: 0x06002F8A RID: 12170 RVA: 0x005B5990 File Offset: 0x005B3B90
		public static void UpdateEntities()
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			LeashedEntity.RecheckActiveSections();
			LeashedEntity._UpdateEntities();
			TimeLogger.UpdateLeashedEntities.AddTime(fromTimestamp);
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x005B59B8 File Offset: 0x005B3BB8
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

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06002F8C RID: 12172 RVA: 0x005B5A3C File Offset: 0x005B3C3C
		public static Rectangle VisualCullingRect
		{
			get
			{
				Rectangle result = new Rectangle((int)Main.screenPosition.X, (int)Main.screenPosition.Y, Main.screenWidth, Main.screenHeight);
				result.Inflate(512, 512);
				return result;
			}
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x005B5A84 File Offset: 0x005B3C84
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

		// Token: 0x06002F8E RID: 12174 RVA: 0x005B5B18 File Offset: 0x005B3D18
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

		// Token: 0x06002F8F RID: 12175 RVA: 0x005B5B42 File Offset: 0x005B3D42
		private static void SyncEntitiesInSection(int toClient, Point sectionCoordinates)
		{
			LeashedEntity.GetSection(sectionCoordinates).Sync(toClient);
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x005B5B50 File Offset: 0x005B3D50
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

		// Token: 0x06002F91 RID: 12177 RVA: 0x005B5BF8 File Offset: 0x005B3DF8
		public virtual LeashedEntity NewInstance()
		{
			LeashedEntity leashedEntity = (LeashedEntity)Activator.CreateInstance(base.GetType(), true);
			leashedEntity.Type = this.Type;
			return leashedEntity;
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void Spawn(bool newlyAdded)
		{
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void Despawn()
		{
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void Update()
		{
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void Draw()
		{
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void NetSend(BinaryWriter writer, bool full)
		{
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void NetReceive(BinaryReader reader, bool full)
		{
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x005B5C18 File Offset: 0x005B3E18
		public bool NearbySectionsMissing(int fluff = 3)
		{
			if (Main.netMode != 1)
			{
				return false;
			}
			Point point = this.position.ToTileCoordinates().ClampedInWorld(fluff);
			return Main.tile[point.X - fluff, point.Y] == null || Main.tile[point.X + fluff, point.Y] == null || Main.tile[point.X, point.Y - fluff] == null || Main.tile[point.X, point.Y + fluff] == null;
		}

		// Token: 0x04005FCA RID: 24522
		private static readonly LeashedEntity.SectionEntityList[,] BySection = new LeashedEntity.SectionEntityList[Main.maxTilesX / 200 + 1, Main.maxTilesY / 150 + 1];

		// Token: 0x04005FCB RID: 24523
		private static readonly List<LeashedEntity.SectionEntityList> ActiveSectionList = new List<LeashedEntity.SectionEntityList>();

		// Token: 0x04005FCC RID: 24524
		private static readonly List<LeashedEntity> ByWhoAmI = new List<LeashedEntity>();

		// Token: 0x04005FCD RID: 24525
		private int sectionSlot;

		// Token: 0x04005FCE RID: 24526
		public bool active;

		// Token: 0x04005FCF RID: 24527
		public int whoAmI;

		// Token: 0x04005FD2 RID: 24530
		public Vector2 position;

		// Token: 0x04005FD3 RID: 24531
		public Vector2 velocity;

		// Token: 0x04005FD4 RID: 24532
		public int direction;

		// Token: 0x04005FD5 RID: 24533
		public int width;

		// Token: 0x04005FD6 RID: 24534
		public int height;

		// Token: 0x04005FD7 RID: 24535
		private const int StreamingRate = 1024;

		// Token: 0x0200050C RID: 1292
		public class NetModule : Terraria.Net.NetModule
		{
			// Token: 0x06002F9A RID: 12186 RVA: 0x005B5CAC File Offset: 0x005B3EAC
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

			// Token: 0x06002F9B RID: 12187 RVA: 0x005B5D20 File Offset: 0x005B3F20
			public static void Remove(int slot)
			{
				NetPacket packet = Terraria.Net.NetModule.CreatePacket<LeashedEntity.NetModule>(65530);
				packet.Writer.Write(0);
				packet.Writer.Write7BitEncodedInt(slot);
				NetManager.Instance.Broadcast(packet, -1);
			}

			// Token: 0x06002F9C RID: 12188 RVA: 0x005B5D60 File Offset: 0x005B3F60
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

			// Token: 0x06002F9D RID: 12189 RVA: 0x005B5E40 File Offset: 0x005B4040
			private void HandleRemove(int slot)
			{
				LeashedEntity e;
				if (LeashedEntity.TryGet(slot, out e))
				{
					LeashedEntity.Remove(e);
				}
			}

			// Token: 0x06002F9E RID: 12190 RVA: 0x005B5E60 File Offset: 0x005B4060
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

			// Token: 0x06002F9F RID: 12191 RVA: 0x005B5F40 File Offset: 0x005B4140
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

			// Token: 0x0200050D RID: 1293
			private enum MessageType
			{
				// Token: 0x04005FD9 RID: 24537
				Remove,
				// Token: 0x04005FDA RID: 24538
				FullSync,
				// Token: 0x04005FDB RID: 24539
				PartialSync
			}
		}

		// Token: 0x0200050F RID: 1295
		public class Registry
		{
			// Token: 0x06002FA3 RID: 12195 RVA: 0x005B5FCC File Offset: 0x005B41CC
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

			// Token: 0x06002FA4 RID: 12196 RVA: 0x005B60B6 File Offset: 0x005B42B6
			public static void Register(LeashedEntity prototype)
			{
				prototype.Type = LeashedEntity.Registry.Prototypes.Count;
				LeashedEntity.Registry.Prototypes.Add(prototype);
			}

			// Token: 0x06002FA5 RID: 12197 RVA: 0x005B60D4 File Offset: 0x005B42D4
			public static T Register<T>() where T : LeashedEntity, new()
			{
				T t = Activator.CreateInstance<T>();
				t.Type = LeashedEntity.Registry.Prototypes.Count;
				T t2 = t;
				LeashedEntity.Registry.Prototypes.Add(t2);
				return t2;
			}

			// Token: 0x06002FA6 RID: 12198 RVA: 0x005B610D File Offset: 0x005B430D
			public static LeashedEntity Get(int type)
			{
				return LeashedEntity.Registry.Prototypes[type];
			}

			// Token: 0x04005FDD RID: 24541
			private static readonly List<LeashedEntity> Prototypes = new List<LeashedEntity>();
		}

		// Token: 0x02000510 RID: 1296
		private class SectionEntityList
		{
			// Token: 0x06002FA9 RID: 12201 RVA: 0x005B6126 File Offset: 0x005B4326
			public SectionEntityList(Point coordinates)
			{
				this.coordinates = coordinates;
			}

			// Token: 0x06002FAA RID: 12202 RVA: 0x005B6144 File Offset: 0x005B4344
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

			// Token: 0x06002FAB RID: 12203 RVA: 0x005B619B File Offset: 0x005B439B
			public void Remove(LeashedEntity e)
			{
				Invariant.Assert(this.list[e.sectionSlot] == e, "LeashedEntity.Remove, entity not in sectionSlot");
				this.list[e.sectionSlot] = null;
				this.emptySlots++;
			}

			// Token: 0x06002FAC RID: 12204 RVA: 0x005B61D4 File Offset: 0x005B43D4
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

			// Token: 0x06002FAD RID: 12205 RVA: 0x005B6248 File Offset: 0x005B4448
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

			// Token: 0x06002FAE RID: 12206 RVA: 0x005B62A4 File Offset: 0x005B44A4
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

			// Token: 0x06002FAF RID: 12207 RVA: 0x005B62EC File Offset: 0x005B44EC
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

			// Token: 0x04005FDE RID: 24542
			public readonly Point coordinates;

			// Token: 0x04005FDF RID: 24543
			public bool active;

			// Token: 0x04005FE0 RID: 24544
			public LeashedEntity[] list = new LeashedEntity[32];

			// Token: 0x04005FE1 RID: 24545
			public int count;

			// Token: 0x04005FE2 RID: 24546
			private int emptySlots;
		}
	}
}
