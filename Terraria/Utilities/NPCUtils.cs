using System;
using Microsoft.Xna.Framework;
using Terraria.Testing;

namespace Terraria.Utilities
{
	// Token: 0x02000205 RID: 517
	public static class NPCUtils
	{
		// Token: 0x06001ECC RID: 7884 RVA: 0x0052D34A File Offset: 0x0052B54A
		public static NPCUtils.TargetSearchResults SearchForTarget(Vector2 position, NPCUtils.TargetSearchFlag flags = NPCUtils.TargetSearchFlag.All, NPCUtils.SearchFilter<Player> playerFilter = null, NPCUtils.SearchFilter<NPC> npcFilter = null)
		{
			return NPCUtils.SearchForTarget(null, position, flags, playerFilter, npcFilter);
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x0052D356 File Offset: 0x0052B556
		public static NPCUtils.TargetSearchResults SearchForTarget(NPC searcher, NPCUtils.TargetSearchFlag flags = NPCUtils.TargetSearchFlag.All, NPCUtils.SearchFilter<Player> playerFilter = null, NPCUtils.SearchFilter<NPC> npcFilter = null)
		{
			return NPCUtils.SearchForTarget(searcher, searcher.Center, flags, playerFilter, npcFilter);
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x0052D368 File Offset: 0x0052B568
		public static NPCUtils.TargetSearchResults SearchForTarget(NPC searcher, Vector2 position, NPCUtils.TargetSearchFlag flags = NPCUtils.TargetSearchFlag.All, NPCUtils.SearchFilter<Player> playerFilter = null, NPCUtils.SearchFilter<NPC> npcFilter = null)
		{
			float num = float.MaxValue;
			int nearestNPCIndex = -1;
			float num2 = float.MaxValue;
			float nearestTankDistance = float.MaxValue;
			int nearestTankIndex = -1;
			NPCUtils.TargetType tankType = NPCUtils.TargetType.Player;
			if ((flags & NPCUtils.TargetSearchFlag.NPCs) != NPCUtils.TargetSearchFlag.None)
			{
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC npc = Main.npc[i];
					if (npc.active && npc.whoAmI != searcher.whoAmI && (npcFilter == null || npcFilter(npc)))
					{
						float num3 = Vector2.DistanceSquared(position, npc.Center);
						if (num3 < num)
						{
							nearestNPCIndex = i;
							num = num3;
						}
					}
				}
			}
			if ((flags & NPCUtils.TargetSearchFlag.Players) != NPCUtils.TargetSearchFlag.None)
			{
				for (int j = 0; j < 255; j++)
				{
					Player player = Main.player[j];
					if (player.active && !player.dead && !player.ghost && (playerFilter == null || playerFilter(player)))
					{
						float num4 = Vector2.Distance(position, player.Center);
						float num5 = num4 - (float)player.aggro;
						bool flag = searcher != null && player.npcTypeNoAggro[searcher.type];
						if (searcher != null && flag && searcher.direction == 0)
						{
							num5 += 1000f;
						}
						if (num5 < num2)
						{
							nearestTankIndex = j;
							num2 = num5;
							nearestTankDistance = num4;
							tankType = NPCUtils.TargetType.Player;
						}
						if (player.tankPet >= 0 && !flag)
						{
							Vector2 center = Main.projectile[player.tankPet].Center;
							num4 = Vector2.Distance(position, center);
							num5 = num4 - 200f;
							if (num5 < num2 && num5 < 200f && Collision.CanHit(position, 0, 0, center, 0, 0))
							{
								nearestTankIndex = j;
								num2 = num5;
								nearestTankDistance = num4;
								tankType = NPCUtils.TargetType.TankPet;
							}
						}
					}
				}
			}
			return new NPCUtils.TargetSearchResults(searcher, nearestNPCIndex, (float)Math.Sqrt((double)num), nearestTankIndex, nearestTankDistance, num2, tankType);
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x0052D528 File Offset: 0x0052B728
		public static void TargetClosestOldOnesInvasion(NPC searcher, bool faceTarget = true, Vector2? checkPosition = null)
		{
			if (Main.netMode == 0)
			{
				Invariant.Assert<string, int>(searcher.SupportsNPCTargets, "Please don't call TargetClosestOldOnesInvasion on NPCs that can't aim at other NPCs, (source of exception is {0} netid: {1})", searcher.TypeName, searcher.netID);
			}
			NPCUtils.TargetSearchResults targetSearchResults = NPCUtils.SearchForTarget(searcher, NPCUtils.TargetSearchFlag.All, NPCUtils.SearchFilters.OnlyPlayersInCertainDistance(searcher.Center, 200f), new NPCUtils.SearchFilter<NPC>(NPCUtils.SearchFilters.OnlyCrystal));
			if (!targetSearchResults.FoundTarget)
			{
				return;
			}
			searcher.target = targetSearchResults.NearestTargetIndex;
			searcher.targetRect = targetSearchResults.NearestTargetHitbox;
			if (searcher.ShouldFaceTarget(ref targetSearchResults, null) && faceTarget)
			{
				searcher.FaceTarget();
			}
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x0052D5BC File Offset: 0x0052B7BC
		public static void TargetClosestNonBees(NPC searcher, bool faceTarget = true, Vector2? checkPosition = null)
		{
			if (Main.netMode == 0)
			{
				Invariant.Assert<string, int>(searcher.SupportsNPCTargets, "Please don't call TargetClosestNonBees on NPCs that can't aim at other NPCs, (source of exception is {0} netid: {1})", searcher.TypeName, searcher.netID);
			}
			NPCUtils.TargetSearchResults targetSearchResults = NPCUtils.SearchForTarget(searcher, NPCUtils.TargetSearchFlag.All, null, new NPCUtils.SearchFilter<NPC>(NPCUtils.SearchFilters.NonBeeNPCs));
			if (!targetSearchResults.FoundTarget)
			{
				return;
			}
			searcher.target = targetSearchResults.NearestTargetIndex;
			searcher.targetRect = targetSearchResults.NearestTargetHitbox;
			if (searcher.ShouldFaceTarget(ref targetSearchResults, null) && faceTarget)
			{
				searcher.FaceTarget();
			}
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x0052D640 File Offset: 0x0052B840
		public static void TargetClosestDownwindFromNPC(NPC searcher, float distanceMaxX, bool faceTarget = true, Vector2? checkPosition = null)
		{
			NPCUtils.TargetSearchResults targetSearchResults = NPCUtils.SearchForTarget(searcher, NPCUtils.TargetSearchFlag.Players, NPCUtils.SearchFilters.DownwindFromNPC(searcher, distanceMaxX), null);
			if (!targetSearchResults.FoundTarget)
			{
				return;
			}
			searcher.target = targetSearchResults.NearestTargetIndex;
			searcher.targetRect = targetSearchResults.NearestTargetHitbox;
			if (searcher.ShouldFaceTarget(ref targetSearchResults, null) && faceTarget)
			{
				searcher.FaceTarget();
			}
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x0052D69C File Offset: 0x0052B89C
		public static void TargetClosestCommon(NPC searcher, bool faceTarget = true, Vector2? checkPosition = null)
		{
			if (Main.netMode == 0)
			{
				Invariant.Assert<string, int>(searcher.SupportsNPCTargets, "Please don't call TargetClosestCommon on NPCs that can't aim at other NPCs, (source of exception is {0} netid: {1})", searcher.TypeName, searcher.netID);
			}
			searcher.TargetClosest(faceTarget);
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x0052D6C8 File Offset: 0x0052B8C8
		public static void TargetClosestBetsy(NPC searcher, bool faceTarget = true, Vector2? checkPosition = null)
		{
			NPCUtils.TargetSearchResults targetSearchResults = NPCUtils.SearchForTarget(searcher, NPCUtils.TargetSearchFlag.All, null, new NPCUtils.SearchFilter<NPC>(NPCUtils.SearchFilters.OnlyCrystal));
			if (!targetSearchResults.FoundTarget)
			{
				return;
			}
			NPCUtils.TargetType value = targetSearchResults.NearestTargetType;
			if (targetSearchResults.FoundTank && !targetSearchResults.NearestTankOwner.dead)
			{
				value = NPCUtils.TargetType.Player;
			}
			searcher.target = targetSearchResults.NearestTargetIndex;
			searcher.targetRect = targetSearchResults.NearestTargetHitbox;
			if (searcher.ShouldFaceTarget(ref targetSearchResults, new NPCUtils.TargetType?(value)) && faceTarget)
			{
				searcher.FaceTarget();
			}
		}

		// Token: 0x02000206 RID: 518
		// (Invoke) Token: 0x06001ED5 RID: 7893
		public delegate bool SearchFilter<T>(T entity) where T : Entity;

		// Token: 0x02000207 RID: 519
		// (Invoke) Token: 0x06001ED9 RID: 7897
		public delegate void NPCTargetingMethod(NPC searcher, bool faceTarget, Vector2? checkPosition);

		// Token: 0x02000208 RID: 520
		public static class SearchFilters
		{
			// Token: 0x06001EDC RID: 7900 RVA: 0x0052D747 File Offset: 0x0052B947
			public static bool OnlyCrystal(NPC npc)
			{
				return npc.type == 548 && !npc.dontTakeDamageFromHostiles;
			}

			// Token: 0x06001EDD RID: 7901 RVA: 0x0052D761 File Offset: 0x0052B961
			public static NPCUtils.SearchFilter<Player> OnlyPlayersInCertainDistance(Vector2 position, float maxDistance)
			{
				return (Player player) => player.Distance(position) <= maxDistance;
			}

			// Token: 0x06001EDE RID: 7902 RVA: 0x0052D784 File Offset: 0x0052B984
			public static bool NonBeeNPCs(NPC npc)
			{
				return (npc.type != 1 || (npc.ai[1] != 1124f && npc.ai[1] != 1125f)) && npc.type != 211 && npc.type != 210 && npc.type != 222 && npc.CanBeChasedBy(null, false);
			}

			// Token: 0x06001EDF RID: 7903 RVA: 0x0052D7E9 File Offset: 0x0052B9E9
			public static NPCUtils.SearchFilter<Player> DownwindFromNPC(NPC npc, float maxDistanceX)
			{
				return delegate(Player player)
				{
					float windSpeedCurrent = Main.windSpeedCurrent;
					float num = player.Center.X - npc.Center.X;
					float num2 = Math.Abs(num);
					float num3 = Math.Abs(player.Center.Y - npc.Center.Y);
					return player.active && !player.dead && num3 < 100f && num2 < maxDistanceX && ((num > 0f && windSpeedCurrent > 0f) || (num < 0f && windSpeedCurrent < 0f));
				};
			}
		}

		// Token: 0x0200020B RID: 523
		public enum TargetType
		{
			// Token: 0x0400192F RID: 6447
			None,
			// Token: 0x04001930 RID: 6448
			NPC,
			// Token: 0x04001931 RID: 6449
			Player,
			// Token: 0x04001932 RID: 6450
			TankPet
		}

		// Token: 0x0200020C RID: 524
		public struct TargetSearchResults
		{
			// Token: 0x17000302 RID: 770
			// (get) Token: 0x06001EE4 RID: 7908 RVA: 0x0052D8C4 File Offset: 0x0052BAC4
			public int NearestTargetIndex
			{
				get
				{
					NPCUtils.TargetType nearestTargetType = this._nearestTargetType;
					if (nearestTargetType == NPCUtils.TargetType.NPC)
					{
						return this.NearestNPC.WhoAmIToTargetingIndex;
					}
					if (nearestTargetType - NPCUtils.TargetType.Player <= 1)
					{
						return this._nearestTankIndex;
					}
					return -1;
				}
			}

			// Token: 0x17000303 RID: 771
			// (get) Token: 0x06001EE5 RID: 7909 RVA: 0x0052D8F8 File Offset: 0x0052BAF8
			public Rectangle NearestTargetHitbox
			{
				get
				{
					switch (this._nearestTargetType)
					{
					case NPCUtils.TargetType.NPC:
						return this.NearestNPC.Hitbox;
					case NPCUtils.TargetType.Player:
						return this.NearestTankOwner.Hitbox;
					case NPCUtils.TargetType.TankPet:
						return Main.projectile[this.NearestTankOwner.tankPet].Hitbox;
					default:
						return Rectangle.Empty;
					}
				}
			}

			// Token: 0x17000304 RID: 772
			// (get) Token: 0x06001EE6 RID: 7910 RVA: 0x0052D956 File Offset: 0x0052BB56
			public NPCUtils.TargetType NearestTargetType
			{
				get
				{
					return this._nearestTargetType;
				}
			}

			// Token: 0x17000305 RID: 773
			// (get) Token: 0x06001EE7 RID: 7911 RVA: 0x0052D95E File Offset: 0x0052BB5E
			public bool FoundTarget
			{
				get
				{
					return this._nearestTargetType > NPCUtils.TargetType.None;
				}
			}

			// Token: 0x17000306 RID: 774
			// (get) Token: 0x06001EE8 RID: 7912 RVA: 0x0052D969 File Offset: 0x0052BB69
			public NPC NearestNPC
			{
				get
				{
					if (this._nearestNPCIndex != -1)
					{
						return Main.npc[this._nearestNPCIndex];
					}
					return null;
				}
			}

			// Token: 0x17000307 RID: 775
			// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x0052D982 File Offset: 0x0052BB82
			public bool FoundNPC
			{
				get
				{
					return this._nearestNPCIndex != -1;
				}
			}

			// Token: 0x17000308 RID: 776
			// (get) Token: 0x06001EEA RID: 7914 RVA: 0x0052D990 File Offset: 0x0052BB90
			public int NearestNPCIndex
			{
				get
				{
					return this._nearestNPCIndex;
				}
			}

			// Token: 0x17000309 RID: 777
			// (get) Token: 0x06001EEB RID: 7915 RVA: 0x0052D998 File Offset: 0x0052BB98
			public float NearestNPCDistance
			{
				get
				{
					return this._nearestNPCDistance;
				}
			}

			// Token: 0x1700030A RID: 778
			// (get) Token: 0x06001EEC RID: 7916 RVA: 0x0052D9A0 File Offset: 0x0052BBA0
			public Player NearestTankOwner
			{
				get
				{
					if (this._nearestTankIndex != -1)
					{
						return Main.player[this._nearestTankIndex];
					}
					return null;
				}
			}

			// Token: 0x1700030B RID: 779
			// (get) Token: 0x06001EED RID: 7917 RVA: 0x0052D9B9 File Offset: 0x0052BBB9
			public bool FoundTank
			{
				get
				{
					return this._nearestTankIndex != -1;
				}
			}

			// Token: 0x1700030C RID: 780
			// (get) Token: 0x06001EEE RID: 7918 RVA: 0x0052D9C7 File Offset: 0x0052BBC7
			public int NearestTankOwnerIndex
			{
				get
				{
					return this._nearestTankIndex;
				}
			}

			// Token: 0x1700030D RID: 781
			// (get) Token: 0x06001EEF RID: 7919 RVA: 0x0052D9CF File Offset: 0x0052BBCF
			public float NearestTankDistance
			{
				get
				{
					return this._nearestTankDistance;
				}
			}

			// Token: 0x1700030E RID: 782
			// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x0052D9D7 File Offset: 0x0052BBD7
			public float AdjustedTankDistance
			{
				get
				{
					return this._adjustedTankDistance;
				}
			}

			// Token: 0x1700030F RID: 783
			// (get) Token: 0x06001EF1 RID: 7921 RVA: 0x0052D9DF File Offset: 0x0052BBDF
			public NPCUtils.TargetType NearestTankType
			{
				get
				{
					return this._nearestTankType;
				}
			}

			// Token: 0x06001EF2 RID: 7922 RVA: 0x0052D9E8 File Offset: 0x0052BBE8
			public TargetSearchResults(NPC searcher, int nearestNPCIndex, float nearestNPCDistance, int nearestTankIndex, float nearestTankDistance, float adjustedTankDistance, NPCUtils.TargetType tankType)
			{
				this._nearestNPCIndex = nearestNPCIndex;
				this._nearestNPCDistance = nearestNPCDistance;
				this._nearestTankIndex = nearestTankIndex;
				this._adjustedTankDistance = adjustedTankDistance;
				this._nearestTankDistance = nearestTankDistance;
				this._nearestTankType = tankType;
				if (this._nearestNPCIndex != -1 && this._nearestTankIndex != -1)
				{
					if (this._nearestNPCDistance < this._adjustedTankDistance)
					{
						this._nearestTargetType = NPCUtils.TargetType.NPC;
						return;
					}
					this._nearestTargetType = tankType;
					return;
				}
				else
				{
					if (this._nearestNPCIndex != -1)
					{
						this._nearestTargetType = NPCUtils.TargetType.NPC;
						return;
					}
					if (this._nearestTankIndex != -1)
					{
						this._nearestTargetType = tankType;
						return;
					}
					this._nearestTargetType = NPCUtils.TargetType.None;
					return;
				}
			}

			// Token: 0x04001933 RID: 6451
			private NPCUtils.TargetType _nearestTargetType;

			// Token: 0x04001934 RID: 6452
			private int _nearestNPCIndex;

			// Token: 0x04001935 RID: 6453
			private float _nearestNPCDistance;

			// Token: 0x04001936 RID: 6454
			private int _nearestTankIndex;

			// Token: 0x04001937 RID: 6455
			private float _nearestTankDistance;

			// Token: 0x04001938 RID: 6456
			private float _adjustedTankDistance;

			// Token: 0x04001939 RID: 6457
			private NPCUtils.TargetType _nearestTankType;
		}

		// Token: 0x0200020D RID: 525
		[Flags]
		public enum TargetSearchFlag
		{
			// Token: 0x0400193B RID: 6459
			None = 0,
			// Token: 0x0400193C RID: 6460
			NPCs = 1,
			// Token: 0x0400193D RID: 6461
			Players = 2,
			// Token: 0x0400193E RID: 6462
			All = 3
		}
	}
}
