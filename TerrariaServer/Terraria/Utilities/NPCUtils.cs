using System;
using Microsoft.Xna.Framework;
using Terraria.Testing;

namespace Terraria.Utilities
{
	// Token: 0x020001A9 RID: 425
	public static class NPCUtils
	{
		// Token: 0x06001A9B RID: 6811 RVA: 0x004F91F6 File Offset: 0x004F73F6
		public static NPCUtils.TargetSearchResults SearchForTarget(Vector2 position, NPCUtils.TargetSearchFlag flags = NPCUtils.TargetSearchFlag.All, NPCUtils.SearchFilter<Player> playerFilter = null, NPCUtils.SearchFilter<NPC> npcFilter = null)
		{
			return NPCUtils.SearchForTarget(null, position, flags, playerFilter, npcFilter);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x004F9202 File Offset: 0x004F7402
		public static NPCUtils.TargetSearchResults SearchForTarget(NPC searcher, NPCUtils.TargetSearchFlag flags = NPCUtils.TargetSearchFlag.All, NPCUtils.SearchFilter<Player> playerFilter = null, NPCUtils.SearchFilter<NPC> npcFilter = null)
		{
			return NPCUtils.SearchForTarget(searcher, searcher.Center, flags, playerFilter, npcFilter);
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x004F9214 File Offset: 0x004F7414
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

		// Token: 0x06001A9E RID: 6814 RVA: 0x004F93D4 File Offset: 0x004F75D4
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

		// Token: 0x06001A9F RID: 6815 RVA: 0x004F9468 File Offset: 0x004F7668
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

		// Token: 0x06001AA0 RID: 6816 RVA: 0x004F94EC File Offset: 0x004F76EC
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

		// Token: 0x06001AA1 RID: 6817 RVA: 0x004F9548 File Offset: 0x004F7748
		public static void TargetClosestCommon(NPC searcher, bool faceTarget = true, Vector2? checkPosition = null)
		{
			if (Main.netMode == 0)
			{
				Invariant.Assert<string, int>(searcher.SupportsNPCTargets, "Please don't call TargetClosestCommon on NPCs that can't aim at other NPCs, (source of exception is {0} netid: {1})", searcher.TypeName, searcher.netID);
			}
			searcher.TargetClosest(faceTarget);
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x004F9574 File Offset: 0x004F7774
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

		// Token: 0x020001AA RID: 426
		// (Invoke) Token: 0x06001AA4 RID: 6820
		public delegate bool SearchFilter<T>(T entity) where T : Entity;

		// Token: 0x020001AB RID: 427
		// (Invoke) Token: 0x06001AA8 RID: 6824
		public delegate void NPCTargetingMethod(NPC searcher, bool faceTarget, Vector2? checkPosition);

		// Token: 0x020001AC RID: 428
		public static class SearchFilters
		{
			// Token: 0x06001AAB RID: 6827 RVA: 0x004F95F3 File Offset: 0x004F77F3
			public static bool OnlyCrystal(NPC npc)
			{
				return npc.type == 548 && !npc.dontTakeDamageFromHostiles;
			}

			// Token: 0x06001AAC RID: 6828 RVA: 0x004F960D File Offset: 0x004F780D
			public static NPCUtils.SearchFilter<Player> OnlyPlayersInCertainDistance(Vector2 position, float maxDistance)
			{
				return (Player player) => player.Distance(position) <= maxDistance;
			}

			// Token: 0x06001AAD RID: 6829 RVA: 0x004F9630 File Offset: 0x004F7830
			public static bool NonBeeNPCs(NPC npc)
			{
				return (npc.type != 1 || (npc.ai[1] != 1124f && npc.ai[1] != 1125f)) && npc.type != 211 && npc.type != 210 && npc.type != 222 && npc.CanBeChasedBy(null, false);
			}

			// Token: 0x06001AAE RID: 6830 RVA: 0x004F9695 File Offset: 0x004F7895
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

		// Token: 0x020001AF RID: 431
		public enum TargetType
		{
			// Token: 0x04001670 RID: 5744
			None,
			// Token: 0x04001671 RID: 5745
			NPC,
			// Token: 0x04001672 RID: 5746
			Player,
			// Token: 0x04001673 RID: 5747
			TankPet
		}

		// Token: 0x020001B0 RID: 432
		public struct TargetSearchResults
		{
			// Token: 0x17000245 RID: 581
			// (get) Token: 0x06001AB3 RID: 6835 RVA: 0x004F9770 File Offset: 0x004F7970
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

			// Token: 0x17000246 RID: 582
			// (get) Token: 0x06001AB4 RID: 6836 RVA: 0x004F97A4 File Offset: 0x004F79A4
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

			// Token: 0x17000247 RID: 583
			// (get) Token: 0x06001AB5 RID: 6837 RVA: 0x004F9802 File Offset: 0x004F7A02
			public NPCUtils.TargetType NearestTargetType
			{
				get
				{
					return this._nearestTargetType;
				}
			}

			// Token: 0x17000248 RID: 584
			// (get) Token: 0x06001AB6 RID: 6838 RVA: 0x004F980A File Offset: 0x004F7A0A
			public bool FoundTarget
			{
				get
				{
					return this._nearestTargetType > NPCUtils.TargetType.None;
				}
			}

			// Token: 0x17000249 RID: 585
			// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x004F9815 File Offset: 0x004F7A15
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

			// Token: 0x1700024A RID: 586
			// (get) Token: 0x06001AB8 RID: 6840 RVA: 0x004F982E File Offset: 0x004F7A2E
			public bool FoundNPC
			{
				get
				{
					return this._nearestNPCIndex != -1;
				}
			}

			// Token: 0x1700024B RID: 587
			// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x004F983C File Offset: 0x004F7A3C
			public int NearestNPCIndex
			{
				get
				{
					return this._nearestNPCIndex;
				}
			}

			// Token: 0x1700024C RID: 588
			// (get) Token: 0x06001ABA RID: 6842 RVA: 0x004F9844 File Offset: 0x004F7A44
			public float NearestNPCDistance
			{
				get
				{
					return this._nearestNPCDistance;
				}
			}

			// Token: 0x1700024D RID: 589
			// (get) Token: 0x06001ABB RID: 6843 RVA: 0x004F984C File Offset: 0x004F7A4C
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

			// Token: 0x1700024E RID: 590
			// (get) Token: 0x06001ABC RID: 6844 RVA: 0x004F9865 File Offset: 0x004F7A65
			public bool FoundTank
			{
				get
				{
					return this._nearestTankIndex != -1;
				}
			}

			// Token: 0x1700024F RID: 591
			// (get) Token: 0x06001ABD RID: 6845 RVA: 0x004F9873 File Offset: 0x004F7A73
			public int NearestTankOwnerIndex
			{
				get
				{
					return this._nearestTankIndex;
				}
			}

			// Token: 0x17000250 RID: 592
			// (get) Token: 0x06001ABE RID: 6846 RVA: 0x004F987B File Offset: 0x004F7A7B
			public float NearestTankDistance
			{
				get
				{
					return this._nearestTankDistance;
				}
			}

			// Token: 0x17000251 RID: 593
			// (get) Token: 0x06001ABF RID: 6847 RVA: 0x004F9883 File Offset: 0x004F7A83
			public float AdjustedTankDistance
			{
				get
				{
					return this._adjustedTankDistance;
				}
			}

			// Token: 0x17000252 RID: 594
			// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x004F988B File Offset: 0x004F7A8B
			public NPCUtils.TargetType NearestTankType
			{
				get
				{
					return this._nearestTankType;
				}
			}

			// Token: 0x06001AC1 RID: 6849 RVA: 0x004F9894 File Offset: 0x004F7A94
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

			// Token: 0x04001674 RID: 5748
			private NPCUtils.TargetType _nearestTargetType;

			// Token: 0x04001675 RID: 5749
			private int _nearestNPCIndex;

			// Token: 0x04001676 RID: 5750
			private float _nearestNPCDistance;

			// Token: 0x04001677 RID: 5751
			private int _nearestTankIndex;

			// Token: 0x04001678 RID: 5752
			private float _nearestTankDistance;

			// Token: 0x04001679 RID: 5753
			private float _adjustedTankDistance;

			// Token: 0x0400167A RID: 5754
			private NPCUtils.TargetType _nearestTankType;
		}

		// Token: 0x020001B1 RID: 433
		[Flags]
		public enum TargetSearchFlag
		{
			// Token: 0x0400167C RID: 5756
			None = 0,
			// Token: 0x0400167D RID: 5757
			NPCs = 1,
			// Token: 0x0400167E RID: 5758
			Players = 2,
			// Token: 0x0400167F RID: 5759
			All = 3
		}
	}
}
