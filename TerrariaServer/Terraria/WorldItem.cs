using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.Testing;

namespace Terraria
{
	// Token: 0x020000FC RID: 252
	public class WorldItem : Entity
	{
		// Token: 0x060017BD RID: 6077 RVA: 0x004EBE61 File Offset: 0x004EA061
		static WorldItem()
		{
			RemoteClient.NetSectionActivated += WorldItem.SyncItemsInSection;
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x004EBE7B File Offset: 0x004EA07B
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"[",
				this.whoAmI,
				"]",
				this.inner
			});
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x004EBEAF File Offset: 0x004EA0AF
		public void ReplaceWith(Item item)
		{
			if (this.inner.IsAir && !item.IsAir)
			{
				throw new Exception("Attempt to create a WorldItem manually?");
			}
			this.inner = item;
			this.inner.newAndShiny = true;
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060017C0 RID: 6080 RVA: 0x004EBEE4 File Offset: 0x004EA0E4
		// (set) Token: 0x060017C1 RID: 6081 RVA: 0x004EBEEC File Offset: 0x004EA0EC
		public Item inner { get; private set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060017C2 RID: 6082 RVA: 0x004EBEF5 File Offset: 0x004EA0F5
		public bool active
		{
			get
			{
				return this.type != 0;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060017C3 RID: 6083 RVA: 0x004EBF00 File Offset: 0x004EA100
		// (set) Token: 0x060017C4 RID: 6084 RVA: 0x004EBF0D File Offset: 0x004EA10D
		public int type
		{
			get
			{
				return this.inner.type;
			}
			set
			{
				this.inner.type = value;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060017C5 RID: 6085 RVA: 0x004EBF1B File Offset: 0x004EA11B
		// (set) Token: 0x060017C6 RID: 6086 RVA: 0x004EBF28 File Offset: 0x004EA128
		public int stack
		{
			get
			{
				return this.inner.stack;
			}
			set
			{
				this.inner.stack = value;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060017C7 RID: 6087 RVA: 0x004EBF36 File Offset: 0x004EA136
		// (set) Token: 0x060017C8 RID: 6088 RVA: 0x004EBF43 File Offset: 0x004EA143
		public byte prefix
		{
			get
			{
				return this.inner.prefix;
			}
			set
			{
				this.inner.prefix = value;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060017C9 RID: 6089 RVA: 0x004EBF51 File Offset: 0x004EA151
		// (set) Token: 0x060017CA RID: 6090 RVA: 0x004EBF5E File Offset: 0x004EA15E
		public Color color
		{
			get
			{
				return this.inner.color;
			}
			set
			{
				this.inner.color = value;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060017CB RID: 6091 RVA: 0x004EBF6C File Offset: 0x004EA16C
		public int value
		{
			get
			{
				return this.inner.value;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060017CC RID: 6092 RVA: 0x004EBF79 File Offset: 0x004EA179
		public int maxStack
		{
			get
			{
				return this.inner.maxStack;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060017CD RID: 6093 RVA: 0x004EBF86 File Offset: 0x004EA186
		public float scale
		{
			get
			{
				return this.inner.scale;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060017CE RID: 6094 RVA: 0x004EBF93 File Offset: 0x004EA193
		public string Name
		{
			get
			{
				return this.inner.Name;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060017CF RID: 6095 RVA: 0x004EBFA0 File Offset: 0x004EA1A0
		public bool IsACoin
		{
			get
			{
				return this.inner.IsACoin;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060017D0 RID: 6096 RVA: 0x004EBFAD File Offset: 0x004EA1AD
		public bool IsAir
		{
			get
			{
				return this.inner.IsAir;
			}
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x004EBFBA File Offset: 0x004EA1BA
		public WorldItem() : this(new Item())
		{
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x004EBFC8 File Offset: 0x004EA1C8
		public WorldItem(Item item)
		{
			this.inner = item;
			this.inner.newAndShiny = true;
			this.width = (this.height = 16);
			this.playerIndexTheItemIsReservedFor = ((Main.netMode == 0) ? Main.myPlayer : 255);
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x004EC018 File Offset: 0x004EA218
		public void TurnToAir()
		{
			this.inner.TurnToAir();
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x004EC025 File Offset: 0x004EA225
		public void Prefix(int prefix)
		{
			this.inner.Prefix(prefix);
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x004EC034 File Offset: 0x004EA234
		public bool OnlyNeedOneInInventory()
		{
			return this.inner.OnlyNeedOneInInventory();
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x004EC044 File Offset: 0x004EA244
		public void TryCombiningIntoNearbyItems()
		{
			if (this.playerIndexTheItemIsReservedFor != Main.myPlayer)
			{
				return;
			}
			if (this.shimmerTime > 0f)
			{
				return;
			}
			if (!this.inner.CanPassivelyStackInWorld())
			{
				return;
			}
			if (this.stack >= this.maxStack)
			{
				return;
			}
			int num = 30;
			for (int i = this.whoAmI + 1; i < 400; i++)
			{
				WorldItem worldItem = Main.item[i];
				if (!worldItem.IsAir && Item.CanStack(this.inner, worldItem.inner) && worldItem.shimmered == this.shimmered && worldItem.playerIndexTheItemIsReservedFor == this.playerIndexTheItemIsReservedFor && Math.Abs(this.position.X - worldItem.position.X) + Math.Abs(this.position.Y - worldItem.position.Y) <= (float)num)
				{
					int num2 = Math.Min(worldItem.stack, this.maxStack - this.stack);
					worldItem.stack -= num2;
					this.stack += num2;
					float amount = (float)num2 / (float)this.stack;
					this.position = Vector2.Lerp(this.position, worldItem.position, amount);
					this.velocity = Vector2.Lerp(this.velocity, worldItem.velocity, amount);
					if (worldItem.stack <= 0)
					{
						worldItem.TurnToAir();
					}
					if (Main.netMode != 0)
					{
						this.SyncItem();
						worldItem.SyncItem();
					}
					if (this.stack >= this.maxStack)
					{
						break;
					}
				}
			}
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x004EC1D8 File Offset: 0x004EA3D8
		public void FindOwner(bool forceAssignToServer = false)
		{
			Invariant.Assert(Main.netMode != 0, "FindOwner in singleplayer");
			if (forceAssignToServer)
			{
				this.timeToKeepReservation = 0;
			}
			if (this.instanced || this.timeToKeepReservation > 0)
			{
				return;
			}
			int num = this.playerIndexTheItemIsReservedFor;
			int num2 = 255;
			if (forceAssignToServer || this.shimmerTime > 0f || (this.grabDelayTime > 0 && this.grabDelayPlayer == 255) || EmergencyStacking.HasPendingTransferInvolving(this))
			{
				num2 = 255;
			}
			else
			{
				float num3 = (float)NPC.sWidth;
				for (int i = 0; i < 255; i++)
				{
					if (this.grabDelayTime <= 0 || this.grabDelayPlayer != i)
					{
						Player player = Main.player[i];
						if (player.active && !player.dead)
						{
							Player.ItemSpaceStatus status = player.ItemSpace(this);
							if (player.CanPullItem(this, status))
							{
								float num4 = Math.Abs(player.position.X + (float)(player.width / 2) - this.position.X - (float)(this.width / 2)) + Math.Abs(player.position.Y + (float)(player.height / 2) - this.position.Y - (float)this.height);
								if (player.manaMagnet && (this.type == 184 || this.type == 1735 || this.type == 1868))
								{
									num4 -= (float)Item.manaGrabRange;
								}
								if (player.lifeMagnet && (this.type == 58 || this.type == 1734 || this.type == 1867))
								{
									num4 -= (float)Item.lifeGrabRange;
								}
								if (this.type == 4143)
								{
									num4 -= (float)Item.manaGrabRange;
								}
								if (num3 > num4)
								{
									num3 = num4;
									num2 = i;
								}
							}
						}
					}
				}
				if (Main.netMode != 0 && num2 != 255)
				{
					Player player2 = Main.player[num2];
					int itemGrabRange = player2.GetItemGrabRange(this);
					Rectangle hitbox = player2.Hitbox;
					hitbox.Inflate(itemGrabRange, itemGrabRange);
					if (!hitbox.Intersects(base.Hitbox) && Wiring.IsHopperInRangeOf(this))
					{
						num2 = 255;
					}
				}
			}
			if (num2 == num)
			{
				return;
			}
			if (Main.netMode == 1)
			{
				this.playerIndexTheItemIsReservedFor = 255;
				NetMessage.SendData(39, -1, -1, null, this.whoAmI, (float)(forceAssignToServer ? 1 : 0), 0f, 0f, 0, 0, 0);
				return;
			}
			if (num != Main.myPlayer && Main.player[num].active)
			{
				this.playerIndexTheItemIsReservedFor = num;
				if (this.timeSinceTheItemHasBeenReservedForSomeone >= 0)
				{
					this.timeSinceTheItemHasBeenReservedForSomeone = -1;
					NetMessage.SendData(39, num, -1, null, this.whoAmI, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
			}
			else
			{
				this.ReserveFor(num2, 15);
			}
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x004EC4A4 File Offset: 0x004EA6A4
		public void ReserveFor(int player, int timeToKeepReservation = 15)
		{
			Invariant.Assert(Main.netMode == 2, "Can only be called on server");
			Invariant.Assert(player == 255 || Main.player[player].active, "Attempted to reserve for a disconnected player");
			if (this.playerIndexTheItemIsReservedFor != 255 && Main.player[this.playerIndexTheItemIsReservedFor].active)
			{
				Invariant.Assert(false, "Already reserved for someone else");
				return;
			}
			this.playerIndexTheItemIsReservedFor = player;
			this.timeSinceTheItemHasBeenReservedForSomeone = 0;
			NetMessage.SendData(22, -1, -1, null, this.whoAmI, (float)timeToKeepReservation, 0f, 0f, 0, 0, 0);
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x004EC540 File Offset: 0x004EA740
		public void ApplySpawnOwnership(NewItemOwnership owner, int localPlayerIndex)
		{
			if (Main.netMode == 1)
			{
				return;
			}
			switch (owner)
			{
			case NewItemOwnership.ReserveForLocalPlayer:
				if (Main.netMode == 2 && localPlayerIndex == 255)
				{
					Invariant.Assert(false, "Item spawned on server with ReserveForLocalPlayer but no local player context");
				}
				else if (Main.netMode != 0)
				{
					this.ReserveFor(localPlayerIndex, WorldItem.DefaultGrabDelay);
					return;
				}
				break;
			case NewItemOwnership.GrabDelayForLocalPlayer:
				this.grabDelayTime = WorldItem.DefaultGrabDelay;
				this.grabDelayPlayer = localPlayerIndex;
				break;
			case NewItemOwnership.GrabDelayForAllPlayers:
				this.grabDelayTime = WorldItem.DefaultGrabDelay;
				this.grabDelayPlayer = 255;
				break;
			}
			if (Main.netMode != 0)
			{
				this.FindOwner(false);
			}
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x004EC5D8 File Offset: 0x004EA7D8
		public void MakeInstanced(Predicate<Player> shouldSpawnForPlayer, int defaultLifetimeOverride = 0)
		{
			if (Main.netMode == 2)
			{
				Main.timeItemSlotCannotBeReusedFor[this.whoAmI] = ((defaultLifetimeOverride > 0) ? defaultLifetimeOverride : 54000);
				for (int i = 0; i < 255; i++)
				{
					if (Main.player[i].active && shouldSpawnForPlayer(Main.player[i]))
					{
						NetMessage.SendData(90, i, -1, null, this.whoAmI, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				this.TurnToAir();
			}
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x004EC65C File Offset: 0x004EA85C
		public void UpdateItem(int i)
		{
			this.whoAmI = i;
			if (Main.timeItemSlotCannotBeReusedFor[i] > 0)
			{
				if (Main.netMode != 2)
				{
					Invariant.Assert(false, "timeItemSlotCannotBeReusedFor set on client?");
					return;
				}
				Main.timeItemSlotCannotBeReusedFor[i]--;
				if (Main.timeItemSlotCannotBeReusedFor[i] == 0)
				{
					NetMessage.SendData(151, -1, -1, null, i, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			if (!this.active)
			{
				return;
			}
			if (this.instanced && Main.netMode == 2)
			{
				Invariant.Assert(false, "Instanced item on the server?");
				this.TurnToAir();
				return;
			}
			float gravity = 0.1f;
			float maxFallSpeed = 7f;
			if (Main.netMode == 1)
			{
				Point point = base.Bottom.ToTileCoordinates();
				if (!WorldGen.IsTileLoaded(point.X, point.Y))
				{
					gravity = 0f;
					this.velocity = Vector2.Zero;
					if (this.instanced && Main.GameUpdateCount % 10U == 0U)
					{
						NetMessage.SendData(159, -1, -1, null, point.X / 200, (float)(point.Y / 150), 0f, 0f, 0, 0, 0);
					}
				}
			}
			Vector2 vector = this.velocity * 0.5f;
			if (this.shimmerWet)
			{
				gravity = 0.065f;
				maxFallSpeed = 4f;
				vector = this.velocity * 0.375f;
			}
			else if (this.honeyWet)
			{
				gravity = 0.05f;
				maxFallSpeed = 3f;
				vector = this.velocity * 0.25f;
			}
			else if (this.wet)
			{
				gravity = 0.08f;
				maxFallSpeed = 5f;
			}
			if (!this.beingGrabbed)
			{
				if (this.type == 205)
				{
					this.TryFillBucket();
				}
				this.UpdateShimmer(ref gravity);
				this.TryCombiningIntoNearbyItems();
				if (this.enemyGrabDelayTime == 0 && this.playerIndexTheItemIsReservedFor == Main.myPlayer)
				{
					this.GetPickedUpByMonsters_Special();
					if (Main.expertMode && this.IsACoin)
					{
						this.GetPickedUpByMonsters_Money();
					}
				}
				this.MoveInWorld(gravity, maxFallSpeed, ref vector);
				if (this.type == 74)
				{
					this.TryGrantingMakeAWishSet();
				}
				if (this.lavaWet)
				{
					this.CheckLavaDeath();
				}
				this.CheckInWorld();
				this.DespawnIfMeetingConditions();
			}
			else
			{
				this.wet = false;
				this.wetCount = 0;
				this.lavaWet = false;
				this.honeyWet = false;
				this.shimmerWet = false;
				this.beingGrabbed = false;
				this.onConveyor = false;
				this.ApplyMovement(ref vector);
			}
			this.UpdateItem_VisualEffects();
			if (this.timeSinceItemSpawned < 2147483547)
			{
				this.timeSinceItemSpawned++;
			}
			if (this.grabDelayTime > 0)
			{
				this.grabDelayTime--;
			}
			if (this.timeToKeepReservation > 0)
			{
				this.timeToKeepReservation--;
			}
			if (this.enemyGrabDelayTime > 0)
			{
				this.enemyGrabDelayTime--;
			}
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x004EC920 File Offset: 0x004EAB20
		private void UpdateShimmer(ref float gravity)
		{
			if (this.shimmered)
			{
				if (Main.rand.Next(30) == 0)
				{
					int num = Dust.NewDust(this.position, this.width, this.height, 309, 0f, 0f, 0, default(Color), 1f);
					Dust dust = Main.dust[num];
					dust.position.X = dust.position.X + (float)Main.rand.Next(-8, 5);
					Dust dust2 = Main.dust[num];
					dust2.position.Y = dust2.position.Y + (float)Main.rand.Next(-8, 5);
					Main.dust[num].scale *= 1.1f;
					Main.dust[num].velocity *= 0.3f;
					int num2 = Main.rand.Next(6);
					if (num2 == 0)
					{
						Main.dust[num].color = new Color(255, 255, 210);
					}
					else if (num2 == 1)
					{
						Main.dust[num].color = new Color(190, 245, 255);
					}
					else if (num2 == 2)
					{
						Main.dust[num].color = new Color(255, 150, 255);
					}
					else
					{
						Main.dust[num].color = new Color(190, 175, 255);
					}
				}
				Lighting.AddLight(base.Center, (1f - this.shimmerTime) * 0.8f, (1f - this.shimmerTime) * 0.8f, (1f - this.shimmerTime) * 0.8f);
				gravity = 0f;
				if (this.shimmerWet)
				{
					if (this.velocity.Y > -4f)
					{
						this.velocity.Y = this.velocity.Y - 0.05f;
					}
				}
				else
				{
					int num3 = 2;
					int num4 = (int)(base.Center.X / 16f);
					int num5 = (int)(base.Center.Y / 16f);
					bool flag = false;
					for (int i = num5; i < num5 + num3; i++)
					{
						if (WorldGen.InWorld(num4, i, 0) && Main.tile[num4, i] != null && Main.tile[num4, i].shimmer() && Main.tile[num4, i].liquid > 0)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						if (this.velocity.Y > -4f)
						{
							this.velocity.Y = this.velocity.Y - 0.05f;
						}
					}
					else
					{
						this.velocity.Y = this.velocity.Y * 0.9f;
					}
				}
			}
			if (this.shimmerWet && !this.shimmered && this.CanShimmerAtPosition())
			{
				this.shimmerTime += 0.01f;
				if (this.shimmerTime > 1f)
				{
					this.shimmerTime = 1f;
				}
				if (this.playerIndexTheItemIsReservedFor == Main.myPlayer)
				{
					if (Main.netMode == 1)
					{
						this.FindOwner(true);
						return;
					}
					if (this.shimmerTime > 0.9f)
					{
						this.shimmerTime = 0.9f;
						this.GetShimmered();
						return;
					}
				}
			}
			else if (this.shimmerTime > 0f)
			{
				this.shimmerTime -= 0.01f;
				if (this.shimmerTime < 0f)
				{
					this.shimmerTime = 0f;
				}
			}
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x004ECC98 File Offset: 0x004EAE98
		private void TryFillBucket()
		{
			if (this.playerIndexTheItemIsReservedFor != Main.myPlayer)
			{
				return;
			}
			if (!Main.raining || (!Main.isThereAWorldSurface && !Main.remixWorld))
			{
				return;
			}
			if (!WorldGen.IsSurfaceForAtmospherics(this.position.ToTileCoordinates()))
			{
				return;
			}
			int num = (int)base.Center.X / 16;
			int num2 = (int)base.Center.Y / 16;
			if (!WorldGen.InWorld(num, num2, 0))
			{
				return;
			}
			if (!WallID.Sets.AllowsWind[(int)Main.tile[num, num2].wall])
			{
				return;
			}
			int num3 = 600;
			if (Main.dayRate > 0 && Main.dayRate < num3)
			{
				num3 /= Main.dayRate;
			}
			if (Main.rand.Next(num3) == 0 && Main.rand.NextFloat() < Main.maxRaining)
			{
				int stack = this.stack;
				this.inner.SetDefaults(206, null);
				this.stack = stack;
				this.SyncItem();
			}
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x004ECD84 File Offset: 0x004EAF84
		private void CheckInWorld()
		{
			if (WorldGen.InWorld(this.position.ToTileCoordinates(), 20))
			{
				return;
			}
			if (ItemID.Sets.RecoverableImportantItem[this.type])
			{
				Point p;
				if ((this.instanced || Main.netMode == 0) && Main.LocalPlayer.SpawnX >= 0)
				{
					p = new Point(Main.LocalPlayer.SpawnX, Main.LocalPlayer.SpawnY);
				}
				else
				{
					p = new Point(Main.spawnTileX, Main.spawnTileY);
				}
				base.Center = p.ToWorldCoordinates(8f, 8f);
				this.velocity = Vector2.Zero;
			}
			else
			{
				this.TurnToAir();
			}
			this.SyncItem();
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x004ECE30 File Offset: 0x004EB030
		private void TryGrantingMakeAWishSet()
		{
			if (this.playerIndexTheItemIsReservedFor != Main.myPlayer)
			{
				return;
			}
			if (!this.wet || this.stack != 1 || this.shimmerWet)
			{
				return;
			}
			if (this.grabDelayTime <= 0 || this.grabDelayPlayer == 255)
			{
				return;
			}
			byte b = Player.FindClosest(this.position, this.width, this.height);
			if (b == 255)
			{
				return;
			}
			if (!Main.player[(int)b].ZoneDesert)
			{
				return;
			}
			this.TurnToAirAndSync();
			int num = 0;
			this.SpawnShimmeredItem(num++, 5655, 1);
			this.SpawnShimmeredItem(num++, 5656, 1);
			this.SpawnShimmeredItem(num++, 5657, 1);
			this.SpawnShimmeredItem(num++, 5658, 1);
			this.SpawnShimmeredItem(num++, 5661, 1);
			ParticleOrchestrator.BroadcastOrRequestParticleSpawn(ParticleOrchestraType.HeroicisSetSpawnSound, new ParticleOrchestraSettings
			{
				PositionInWorld = base.Center
			});
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x004ECF30 File Offset: 0x004EB130
		public void SyncItem()
		{
			NetMessage.SendData(21, -1, -1, null, this.whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x004ECF5F File Offset: 0x004EB15F
		public void TurnToAirAndSync()
		{
			this.TurnToAir();
			this.SyncItem();
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x004ECF6D File Offset: 0x004EB16D
		public void SpawnShimmeredItem(int itemNumber, int type, int stack = 1)
		{
			WorldItem.SpawnShimmeredItem(this.GetItemSource_Misc(ItemSourceID.Shimmer), base.Center, itemNumber, type, stack);
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x004ECF88 File Offset: 0x004EB188
		public static void SpawnShimmeredItem(IEntitySource source, Vector2 center, int itemNumber, int type, int stack = 1)
		{
			Vector2 value = new Vector2((float)(itemNumber * (itemNumber % 2 * 2 - 1)), 0f);
			Item.RequestNewItem(source, center, type, stack, 0, NewItemOwnership.None, new Vector2?(value), delegate(WorldItem item)
			{
				item.shimmerTime = 1f;
				item.shimmered = true;
				item.shimmerWet = true;
				item.wet = true;
			});
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x004ECFDC File Offset: 0x004EB1DC
		private void DespawnIfMeetingConditions()
		{
			if (this.playerIndexTheItemIsReservedFor != Main.myPlayer)
			{
				return;
			}
			if (this.type == 75 && Main.dayTime && !Main.remixWorld && !this.shimmered && !this.beingGrabbed)
			{
				for (int i = 0; i < 10; i++)
				{
					Dust.NewDust(this.position, this.width, this.height, 15, this.velocity.X, this.velocity.Y, 150, default(Color), 1.2f);
				}
				for (int j = 0; j < 3; j++)
				{
					Gore.NewGore(this.position, new Vector2(this.velocity.X, this.velocity.Y), Main.rand.Next(16, 18), 1f);
				}
				this.TurnToAirAndSync();
			}
			if (this.type == 4143 && this.timeSinceItemSpawned > 300)
			{
				for (int k = 0; k < 20; k++)
				{
					Dust.NewDust(this.position, this.width, this.height, 15, this.velocity.X, this.velocity.Y, 150, Color.Lerp(Color.CornflowerBlue, Color.Indigo, Main.rand.NextFloat()), 1.2f);
				}
				this.TurnToAirAndSync();
			}
			if (this.type == 3822 && !DD2Event.Ongoing)
			{
				int num = Main.rand.Next(18, 24);
				for (int l = 0; l < num; l++)
				{
					int num2 = Dust.NewDust(base.Center, 0, 0, 61, 0f, 0f, 0, default(Color), 1.7f);
					Main.dust[num2].velocity *= 8f;
					Dust dust = Main.dust[num2];
					dust.velocity.Y = dust.velocity.Y - 1f;
					Main.dust[num2].position = Vector2.Lerp(Main.dust[num2].position, base.Center, 0.5f);
					Main.dust[num2].noGravity = true;
					Main.dust[num2].noLight = true;
				}
				this.TurnToAirAndSync();
			}
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x004ED23C File Offset: 0x004EB43C
		private void CheckLavaDeath()
		{
			if (this.playerIndexTheItemIsReservedFor != Main.myPlayer || this.IsAir)
			{
				return;
			}
			if (this.type == 267)
			{
				this.VoodooDollLavaDeath();
				return;
			}
			int rare = this.inner.rare;
			if ((rare != 0 && rare != -1) || ItemID.Sets.IsLavaImmuneRegardlessOfRarity[this.type])
			{
				return;
			}
			this.TurnToAirAndSync();
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x004ED2A4 File Offset: 0x004EB4A4
		private void VoodooDollLavaDeath()
		{
			if (Main.netMode == 1)
			{
				this.FindOwner(true);
				return;
			}
			int num = this.stack;
			this.TurnToAirAndSync();
			bool flag = false;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (Main.npc[i].active && Main.npc[i].type == 22)
				{
					int num2 = -Main.npc[i].direction;
					if (Main.npc[i].IsNPCValidForBestiaryKillCredit())
					{
						Main.BestiaryTracker.Kills.RegisterKill(Main.npc[i]);
					}
					Main.npc[i].StrikeNPCNoInteraction(9999, 10f, -num2);
					num--;
					flag = true;
					NPC.SpawnWOF(this.position);
				}
			}
			if (flag)
			{
				List<int> list = new List<int>();
				for (int j = 0; j < Main.maxNPCs; j++)
				{
					if (num <= 0)
					{
						break;
					}
					NPC npc = Main.npc[j];
					if (npc.active && npc.isLikeATownNPC)
					{
						list.Add(j);
					}
				}
				while (num > 0 && list.Count > 0)
				{
					int index = Main.rand.Next(list.Count);
					int num3 = list[index];
					list.RemoveAt(index);
					int num4 = -Main.npc[num3].direction;
					if (Main.npc[num3].IsNPCValidForBestiaryKillCredit())
					{
						Main.BestiaryTracker.Kills.RegisterKill(Main.npc[num3]);
					}
					Main.npc[num3].StrikeNPCNoInteraction(9999, 10f, -num4);
					num--;
				}
			}
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x004ED43C File Offset: 0x004EB63C
		private bool CanShimmerAtPosition()
		{
			if (!this.inner.CanShimmer())
			{
				return false;
			}
			int num = (int)(base.Center.X / 16f);
			int num2 = (int)(this.position.Y / 16f - 1f);
			Tile tile = Main.tile[num, num2];
			return WorldGen.InWorld(num, num2, 0) && tile != null && tile.liquid != 0 && tile.shimmer();
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x004ED4B0 File Offset: 0x004EB6B0
		private void MoveInWorld(float gravity, float maxFallSpeed, ref Vector2 wetVelocity)
		{
			if (!this.shimmered && ItemID.Sets.ItemNoGravity[this.type])
			{
				this.velocity.X = this.velocity.X * 0.95f;
				if ((double)this.velocity.X < 0.1 && (double)this.velocity.X > -0.1)
				{
					this.velocity.X = 0f;
				}
				this.velocity.Y = this.velocity.Y * 0.95f;
				if ((double)this.velocity.Y < 0.1 && (double)this.velocity.Y > -0.1)
				{
					this.velocity.Y = 0f;
				}
			}
			else
			{
				bool flag = false;
				if (this.shimmered && this.active)
				{
					int num = 50;
					for (int i = 0; i < 400; i++)
					{
						if (this.whoAmI != i && Main.item[i].active && Main.item[i].shimmered)
						{
							if (num-- <= 0)
							{
								break;
							}
							float num2 = (float)((this.width + Main.item[i].width) / 2);
							if (Math.Abs(base.Center.X - Main.item[i].Center.X) <= num2 && Math.Abs(base.Center.Y - Main.item[i].Center.Y) <= num2)
							{
								flag = true;
								float num3 = Vector2.Distance(base.Center, Main.item[i].Center);
								num2 /= num3;
								if (num2 > 10f)
								{
									num2 = 10f;
								}
								if (base.Center.X < Main.item[i].Center.X)
								{
									if (this.velocity.X > -3f * num2)
									{
										this.velocity.X = this.velocity.X - 0.1f * num2;
									}
									if (Main.item[i].velocity.X < 3f)
									{
										WorldItem worldItem = Main.item[i];
										worldItem.velocity.X = worldItem.velocity.X + 0.1f * num2;
									}
								}
								else if (base.Center.X > Main.item[i].Center.X)
								{
									if (this.velocity.X < 3f * num2)
									{
										this.velocity.X = this.velocity.X + 0.1f * num2;
									}
									if (Main.item[i].velocity.X > -3f)
									{
										WorldItem worldItem2 = Main.item[i];
										worldItem2.velocity.X = worldItem2.velocity.X - 0.1f * num2;
									}
								}
								else if (this.whoAmI < i)
								{
									if (this.velocity.X > -3f * num2)
									{
										this.velocity.X = this.velocity.X - 0.1f * num2;
									}
									if (Main.item[i].velocity.X < 3f * num2)
									{
										WorldItem worldItem3 = Main.item[i];
										worldItem3.velocity.X = worldItem3.velocity.X + 0.1f * num2;
									}
								}
							}
						}
					}
				}
				this.velocity.Y = this.velocity.Y + gravity;
				if (this.velocity.Y > maxFallSpeed)
				{
					this.velocity.Y = maxFallSpeed;
				}
				this.velocity.X = this.velocity.X * 0.95f;
				if ((double)this.velocity.X < 0.1 && (double)this.velocity.X > -0.1)
				{
					this.velocity.X = 0f;
				}
				if (flag)
				{
					this.velocity.X = this.velocity.X * 0.8f;
				}
			}
			this.onConveyor = Collision.ApplyConveyorBeltMovementToVelocity(this, ref this.velocity);
			bool flag2 = Collision.LavaCollision(this.position, this.width, this.height);
			if (flag2)
			{
				this.lavaWet = true;
			}
			bool flag3 = Collision.WetCollision(this.position, this.width, this.height);
			if (Collision.honey)
			{
				this.honeyWet = true;
			}
			if (Collision.shimmer)
			{
				this.shimmerWet = true;
			}
			if (flag3)
			{
				if (!this.wet)
				{
					if (this.wetCount == 0)
					{
						this.wetCount = 20;
						if (!flag2)
						{
							if (this.shimmerWet)
							{
								for (int j = 0; j < 10; j++)
								{
									int num4 = Dust.NewDust(new Vector2(this.position.X - 6f, this.position.Y + (float)(this.height / 2) - 8f), this.width + 12, 24, 308, 0f, 0f, 0, default(Color), 1f);
									Dust dust = Main.dust[num4];
									dust.velocity.Y = dust.velocity.Y - 4f;
									Dust dust2 = Main.dust[num4];
									dust2.velocity.X = dust2.velocity.X * 2.5f;
									Main.dust[num4].scale = 0.8f;
									Main.dust[num4].noGravity = true;
									int num5 = Main.rand.Next(6);
									if (num5 == 0)
									{
										Main.dust[num4].color = new Color(255, 255, 210);
									}
									else if (num5 == 1)
									{
										Main.dust[num4].color = new Color(190, 245, 255);
									}
									else if (num5 == 2)
									{
										Main.dust[num4].color = new Color(255, 150, 255);
									}
									else
									{
										Main.dust[num4].color = new Color(190, 175, 255);
									}
								}
								SoundEngine.PlaySound(19, (int)this.position.X, (int)this.position.Y, 4, 1f, 0f);
							}
							else if (this.honeyWet)
							{
								for (int k = 0; k < 5; k++)
								{
									int num6 = Dust.NewDust(new Vector2(this.position.X - 6f, this.position.Y + (float)(this.height / 2) - 8f), this.width + 12, 24, 152, 0f, 0f, 0, default(Color), 1f);
									Dust dust3 = Main.dust[num6];
									dust3.velocity.Y = dust3.velocity.Y - 1f;
									Dust dust4 = Main.dust[num6];
									dust4.velocity.X = dust4.velocity.X * 2.5f;
									Main.dust[num6].scale = 1.3f;
									Main.dust[num6].alpha = 100;
									Main.dust[num6].noGravity = true;
								}
								SoundEngine.PlaySound(19, (int)this.position.X, (int)this.position.Y, 1, 1f, 0f);
							}
							else
							{
								for (int l = 0; l < 10; l++)
								{
									int num7 = Dust.NewDust(new Vector2(this.position.X - 6f, this.position.Y + (float)(this.height / 2) - 8f), this.width + 12, 24, Dust.dustWater(), 0f, 0f, 0, default(Color), 1f);
									Dust dust5 = Main.dust[num7];
									dust5.velocity.Y = dust5.velocity.Y - 4f;
									Dust dust6 = Main.dust[num7];
									dust6.velocity.X = dust6.velocity.X * 2.5f;
									Main.dust[num7].scale *= 0.8f;
									Main.dust[num7].alpha = 100;
									Main.dust[num7].noGravity = true;
								}
								SoundEngine.PlaySound(19, (int)this.position.X, (int)this.position.Y, 1, 1f, 0f);
							}
						}
						else
						{
							for (int m = 0; m < 5; m++)
							{
								int num8 = Dust.NewDust(new Vector2(this.position.X - 6f, this.position.Y + (float)(this.height / 2) - 8f), this.width + 12, 24, 35, 0f, 0f, 0, default(Color), 1f);
								Dust dust7 = Main.dust[num8];
								dust7.velocity.Y = dust7.velocity.Y - 1.5f;
								Dust dust8 = Main.dust[num8];
								dust8.velocity.X = dust8.velocity.X * 2.5f;
								Main.dust[num8].scale = 1.3f;
								Main.dust[num8].alpha = 100;
								Main.dust[num8].noGravity = true;
							}
							SoundEngine.PlaySound(19, (int)this.position.X, (int)this.position.Y, 1, 1f, 0f);
						}
					}
					this.wet = true;
				}
			}
			else if (this.wet)
			{
				this.wet = false;
				if (this.wetCount == 0)
				{
					this.wetCount = 20;
					if (!this.lavaWet)
					{
						if (this.shimmerWet)
						{
							for (int n = 0; n < 10; n++)
							{
								int num9 = Dust.NewDust(new Vector2(this.position.X - 6f, this.position.Y + (float)(this.height / 2) - 8f), this.width + 12, 24, 308, 0f, 0f, 0, default(Color), 1f);
								Dust dust9 = Main.dust[num9];
								dust9.velocity.Y = dust9.velocity.Y - 4f;
								Dust dust10 = Main.dust[num9];
								dust10.velocity.X = dust10.velocity.X * 2.5f;
								Main.dust[num9].scale = 0.8f;
								Main.dust[num9].noGravity = true;
								int num10 = Main.rand.Next(6);
								if (num10 == 0)
								{
									Main.dust[num9].color = new Color(255, 255, 210);
								}
								else if (num10 == 1)
								{
									Main.dust[num9].color = new Color(190, 245, 255);
								}
								else if (num10 == 2)
								{
									Main.dust[num9].color = new Color(255, 150, 255);
								}
								else
								{
									Main.dust[num9].color = new Color(190, 175, 255);
								}
							}
							SoundEngine.PlaySound(19, (int)this.position.X, (int)this.position.Y, 5, 1f, 0f);
						}
						else if (this.honeyWet)
						{
							for (int num11 = 0; num11 < 5; num11++)
							{
								int num12 = Dust.NewDust(new Vector2(this.position.X - 6f, this.position.Y + (float)(this.height / 2) - 8f), this.width + 12, 24, 152, 0f, 0f, 0, default(Color), 1f);
								Dust dust11 = Main.dust[num12];
								dust11.velocity.Y = dust11.velocity.Y - 1f;
								Dust dust12 = Main.dust[num12];
								dust12.velocity.X = dust12.velocity.X * 2.5f;
								Main.dust[num12].scale = 1.3f;
								Main.dust[num12].alpha = 100;
								Main.dust[num12].noGravity = true;
							}
							SoundEngine.PlaySound(19, (int)this.position.X, (int)this.position.Y, 1, 1f, 0f);
						}
						else
						{
							for (int num13 = 0; num13 < 10; num13++)
							{
								int num14 = Dust.NewDust(new Vector2(this.position.X - 6f, this.position.Y + (float)(this.height / 2)), this.width + 12, 24, Dust.dustWater(), 0f, 0f, 0, default(Color), 1f);
								Dust dust13 = Main.dust[num14];
								dust13.velocity.Y = dust13.velocity.Y - 4f;
								Dust dust14 = Main.dust[num14];
								dust14.velocity.X = dust14.velocity.X * 2.5f;
								Main.dust[num14].scale *= 0.8f;
								Main.dust[num14].alpha = 100;
								Main.dust[num14].noGravity = true;
							}
							SoundEngine.PlaySound(19, (int)this.position.X, (int)this.position.Y, 1, 1f, 0f);
						}
					}
					else
					{
						for (int num15 = 0; num15 < 5; num15++)
						{
							int num16 = Dust.NewDust(new Vector2(this.position.X - 6f, this.position.Y + (float)(this.height / 2) - 8f), this.width + 12, 24, 35, 0f, 0f, 0, default(Color), 1f);
							Dust dust15 = Main.dust[num16];
							dust15.velocity.Y = dust15.velocity.Y - 1.5f;
							Dust dust16 = Main.dust[num16];
							dust16.velocity.X = dust16.velocity.X * 2.5f;
							Main.dust[num16].scale = 1.3f;
							Main.dust[num16].alpha = 100;
							Main.dust[num16].noGravity = true;
						}
						SoundEngine.PlaySound(19, (int)this.position.X, (int)this.position.Y, 1, 1f, 0f);
					}
				}
			}
			if (!this.wet)
			{
				this.lavaWet = false;
				this.honeyWet = false;
				this.shimmerWet = false;
			}
			if (this.wetCount > 0)
			{
				this.wetCount -= 1;
			}
			if (this.wet)
			{
				if (this.wet)
				{
					Vector2 velocity = this.velocity;
					this.velocity = Collision.TileCollision(this.position, this.velocity, this.width, this.height, false, false, 1, false, true, true);
					if (this.velocity.X != velocity.X)
					{
						wetVelocity.X = this.velocity.X;
					}
					if (this.velocity.Y != velocity.Y)
					{
						wetVelocity.Y = this.velocity.Y;
					}
				}
			}
			else
			{
				this.velocity = Collision.TileCollision(this.position, this.velocity, this.width, this.height, false, false, 1, false, true, true);
			}
			this.ApplyMovement(ref wetVelocity);
			Vector4 vector = Collision.SlopeCollision(this.position, this.velocity, this.width, this.height, gravity, false, true);
			this.position.X = vector.X;
			this.position.Y = vector.Y;
			this.velocity.X = vector.Z;
			this.velocity.Y = vector.W;
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x004EE483 File Offset: 0x004EC683
		private void ApplyMovement(ref Vector2 wetVelocity)
		{
			if (this.wet)
			{
				this.position += wetVelocity;
				return;
			}
			this.position += this.velocity;
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x004EE4BC File Offset: 0x004EC6BC
		private void GetPickedUpByMonsters_Special()
		{
			bool flag = false;
			bool flag2 = false;
			int type = this.type;
			if ((type == 89 || type == 3507) && !NPC.unlockedSlimeCopperSpawn)
			{
				flag = true;
				flag2 = true;
			}
			if (!flag2)
			{
				return;
			}
			bool flag3 = false;
			Rectangle hitbox = base.Hitbox;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active && flag && npc.type >= 0 && npc.type < (int)NPCID.Count && NPCID.Sets.CanConvertIntoCopperSlimeTownNPC[npc.type] && hitbox.Intersects(npc.Hitbox))
				{
					flag3 = true;
					NPC.TransformCopperSlime(i);
					break;
				}
			}
			if (flag3)
			{
				this.TurnToAirAndSync();
			}
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x004EE574 File Offset: 0x004EC774
		private void GetPickedUpByMonsters_Money()
		{
			Rectangle rectangle = new Rectangle((int)this.position.X, (int)this.position.Y, this.width, this.height);
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active && npc.lifeMax > 5 && !npc.friendly && !npc.immortal && !npc.dontTakeDamage && !npc.SpawnedFromStatue && !NPCID.Sets.CantTakeLunchMoney[npc.type])
				{
					float num = (float)this.stack;
					float num2 = 1f;
					if (this.type == 72)
					{
						num2 = 100f;
					}
					if (this.type == 73)
					{
						num2 = 10000f;
					}
					if (this.type == 74)
					{
						num2 = 1000000f;
					}
					num *= num2;
					float num3 = (float)npc.extraValue;
					int num4 = npc.realLife;
					NPC npc2 = npc;
					if (num4 >= 0 && Main.npc[num4].active)
					{
						npc2 = Main.npc[num4];
						num3 = (float)npc2.extraValue;
					}
					else
					{
						num4 = -1;
					}
					if (num3 < num && num3 + num < 999000000f)
					{
						Rectangle value = new Rectangle((int)npc.position.X, (int)npc.position.Y, npc.width, npc.height);
						if (rectangle.Intersects(value))
						{
							float num5 = (float)Main.rand.Next(50, 76) * 0.01f;
							if (this.type == 71)
							{
								num5 += (float)Main.rand.Next(51) * 0.01f;
							}
							if (this.type == 72)
							{
								num5 += (float)Main.rand.Next(26) * 0.01f;
							}
							if (num5 > 1f)
							{
								num5 = 1f;
							}
							int num6 = (int)((float)this.stack * num5);
							if (num6 < 1)
							{
								num6 = 1;
							}
							if (num6 > this.stack)
							{
								num6 = this.stack;
							}
							this.stack -= num6;
							int num7 = (int)((float)num6 * num2);
							int number = i;
							if (num4 >= 0)
							{
								number = num4;
							}
							npc2.extraValue += num7;
							if (Main.netMode == 0)
							{
								npc2.moneyPing(this.position);
							}
							else
							{
								NetMessage.SendData(92, -1, -1, null, number, (float)num7, this.position.X, this.position.Y, 0, 0, 0);
							}
							if (this.stack <= 0)
							{
								this.TurnToAir();
							}
							this.SyncItem();
						}
					}
				}
			}
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x004EE810 File Offset: 0x004ECA10
		private void UpdateItem_VisualEffects()
		{
			if (this.type == 5043)
			{
				float num = (float)Main.rand.Next(90, 111) * 0.01f;
				num *= (Main.essScale + 0.5f) / 2f;
				Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.25f * num, 0.25f * num, 0.25f * num);
				return;
			}
			if (this.type == 116)
			{
				float num2 = (float)Main.rand.Next(95, 106) * 0.01f;
				Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.56f * num2, 0.43f * num2, 0.15f * num2);
				if (Main.rand.Next(250) == 0)
				{
					int num3 = Dust.NewDust(this.position, this.width, this.height, 6, 0f, 0f, 0, default(Color), (float)Main.rand.Next(3));
					if (Main.dust[num3].scale > 1f)
					{
						Main.dust[num3].noGravity = true;
						return;
					}
				}
			}
			else
			{
				if (this.type == 3191)
				{
					float num4 = (float)Main.rand.Next(90, 111) * 0.01f;
					num4 *= (Main.essScale + 0.5f) / 2f;
					Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.3f * num4, 0.1f * num4, 0.25f * num4);
					return;
				}
				if (this.type == 520 || this.type == 3454)
				{
					float num5 = (float)Main.rand.Next(90, 111) * 0.01f;
					num5 *= Main.essScale;
					Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.5f * num5, 0.1f * num5, 0.25f * num5);
					return;
				}
				if (this.type == 521 || this.type == 3455)
				{
					float num6 = (float)Main.rand.Next(90, 111) * 0.01f;
					num6 *= Main.essScale;
					Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.25f * num6, 0.1f * num6, 0.5f * num6);
					return;
				}
				if (this.type == 547 || this.type == 3453)
				{
					float num7 = (float)Main.rand.Next(90, 111) * 0.01f;
					num7 *= Main.essScale;
					Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.5f * num7, 0.3f * num7, 0.05f * num7);
					return;
				}
				if (this.type == 548)
				{
					float num8 = (float)Main.rand.Next(90, 111) * 0.01f;
					num8 *= Main.essScale;
					Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.1f * num8, 0.1f * num8, 0.6f * num8);
					return;
				}
				if (this.type == 575)
				{
					float num9 = (float)Main.rand.Next(90, 111) * 0.01f;
					num9 *= Main.essScale;
					Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.1f * num9, 0.3f * num9, 0.5f * num9);
					return;
				}
				if (this.type == 549)
				{
					float num10 = (float)Main.rand.Next(90, 111) * 0.01f;
					num10 *= Main.essScale;
					Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.1f * num10, 0.5f * num10, 0.2f * num10);
					return;
				}
				if (this.type == 58 || this.type == 1734 || this.type == 1867)
				{
					float num11 = (float)Main.rand.Next(90, 111) * 0.01f;
					num11 *= Main.essScale * 0.5f;
					Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.5f * num11, 0.1f * num11, 0.1f * num11);
					return;
				}
				if (this.type == 184 || this.type == 1735 || this.type == 1868 || this.type == 4143)
				{
					float num12 = (float)Main.rand.Next(90, 111) * 0.01f;
					num12 *= Main.essScale * 0.5f;
					Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.1f * num12, 0.1f * num12, 0.5f * num12);
					return;
				}
				if (this.type == 522)
				{
					float num13 = (float)Main.rand.Next(90, 111) * 0.01f;
					num13 *= Main.essScale * 0.2f;
					Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.5f * num13, 1f * num13, 0.1f * num13);
					return;
				}
				if (this.type == 1332)
				{
					float num14 = (float)Main.rand.Next(90, 111) * 0.01f;
					num14 *= Main.essScale * 0.2f;
					Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 1f * num14, 1f * num14, 0.1f * num14);
					return;
				}
				if (this.type == 3456)
				{
					Lighting.AddLight(base.Center, new Vector3(0.2f, 0.4f, 0.5f) * Main.essScale);
					return;
				}
				if (this.type == 3457)
				{
					Lighting.AddLight(base.Center, new Vector3(0.4f, 0.2f, 0.5f) * Main.essScale);
					return;
				}
				if (this.type == 3458)
				{
					Lighting.AddLight(base.Center, new Vector3(0.5f, 0.4f, 0.2f) * Main.essScale);
					return;
				}
				if (this.type == 3459)
				{
					Lighting.AddLight(base.Center, new Vector3(0.2f, 0.2f, 0.5f) * Main.essScale);
					return;
				}
				if (this.type == 501)
				{
					if (Main.rand.Next(6) == 0)
					{
						int num15 = Dust.NewDust(this.position, this.width, this.height, 55, 0f, 0f, 200, this.color, 1f);
						Main.dust[num15].velocity *= 0.3f;
						Main.dust[num15].scale *= 0.5f;
						return;
					}
				}
				else
				{
					if (this.type == 3822)
					{
						Lighting.AddLight(base.Center, 0.1f, 0.3f, 0.1f);
						return;
					}
					if (this.type == 1970)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.75f, 0f, 0.75f);
						return;
					}
					if (this.type == 1972)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0f, 0f, 0.75f);
						return;
					}
					if (this.type == 1971)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.75f, 0.75f, 0f);
						return;
					}
					if (this.type == 1973)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0f, 0.75f, 0f);
						return;
					}
					if (this.type == 1974)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.75f, 0f, 0f);
						return;
					}
					if (this.type == 1975)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.75f, 0.75f, 0.75f);
						return;
					}
					if (this.type == 1976)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.75f, 0.375f, 0f);
						return;
					}
					if (this.type == 2679)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.6f, 0f, 0.6f);
						return;
					}
					if (this.type == 2687)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0f, 0f, 0.6f);
						return;
					}
					if (this.type == 2689)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.6f, 0.6f, 0f);
						return;
					}
					if (this.type == 2683)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0f, 0.6f, 0f);
						return;
					}
					if (this.type == 2685)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.6f, 0f, 0f);
						return;
					}
					if (this.type == 2681)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.6f, 0.6f, 0.6f);
						return;
					}
					if (this.type == 2677)
					{
						Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.6f, 0.375f, 0f);
						return;
					}
					if (this.type == 105)
					{
						if (!this.wet)
						{
							Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 1f, 0.95f, 0.8f);
							return;
						}
					}
					else
					{
						if (this.type == 2701)
						{
							Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.7f, 0.65f, 0.55f);
							return;
						}
						if (this.inner.createTile == 4)
						{
							int placeStyle = this.inner.placeStyle;
							if ((!this.wet && ItemID.Sets.Torches[this.type]) || ItemID.Sets.WaterTorches[this.type])
							{
								Lighting.AddLight(base.Center, placeStyle);
								return;
							}
						}
						else if (this.type == 3114)
						{
							if (!this.wet)
							{
								Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 1f, 0f, 1f);
								return;
							}
						}
						else if (this.type == 1245)
						{
							if (!this.wet)
							{
								Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 1f, 0.5f, 0f);
								return;
							}
						}
						else if (this.type == 433)
						{
							if (!this.wet)
							{
								Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.5f * Main.demonTorch + 1f * (1f - Main.demonTorch), 0.3f, 1f * Main.demonTorch + 0.5f * (1f - Main.demonTorch));
								return;
							}
						}
						else
						{
							if (this.type == 523)
							{
								Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.85f, 1.2f, 0.7f);
								return;
							}
							if (this.type == 974)
							{
								if (!this.wet)
								{
									Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.75f, 0.85f, 1.4f);
									return;
								}
							}
							else
							{
								if (this.type == 1333)
								{
									Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 1.25f, 1.25f, 0.7f);
									return;
								}
								if (this.type == 4383)
								{
									if (!this.wet)
									{
										Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 1.4f, 0.85f, 0.55f);
										return;
									}
								}
								else if (this.type == 5293)
								{
									if (!this.wet)
									{
										Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.25f, 0.65f, 1f);
										return;
									}
								}
								else if (this.type == 5353)
								{
									if (!this.wet)
									{
										Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.81f, 0.72f, 1f);
										return;
									}
								}
								else
								{
									if (this.type == 4384)
									{
										Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.25f, 1.3f, 0.8f);
										return;
									}
									if (this.type == 3045)
									{
										Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), (float)Main.DiscoR / 255f, (float)Main.DiscoG / 255f, (float)Main.DiscoB / 255f);
										return;
									}
									if (this.type == 3004)
									{
										Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.95f, 0.65f, 1.3f);
										return;
									}
									if (this.type == 2274)
									{
										float r = 0.75f;
										float g = 1.3499999f;
										float b = 1.5f;
										if (!this.wet)
										{
											Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), r, g, b);
											return;
										}
									}
									else if (this.type >= 427 && this.type <= 432)
									{
										if (!this.wet)
										{
											float r2 = 0f;
											float g2 = 0f;
											float b2 = 0f;
											int num16 = this.type - 426;
											if (num16 == 1)
											{
												r2 = 0.1f;
												g2 = 0.2f;
												b2 = 1.1f;
											}
											if (num16 == 2)
											{
												r2 = 1f;
												g2 = 0.1f;
												b2 = 0.1f;
											}
											if (num16 == 3)
											{
												r2 = 0f;
												g2 = 1f;
												b2 = 0.1f;
											}
											if (num16 == 4)
											{
												r2 = 0.9f;
												g2 = 0f;
												b2 = 0.9f;
											}
											if (num16 == 5)
											{
												r2 = 1.3f;
												g2 = 1.3f;
												b2 = 1.3f;
											}
											if (num16 == 6)
											{
												r2 = 0.9f;
												g2 = 0.9f;
												b2 = 0f;
											}
											Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), r2, g2, b2);
											return;
										}
									}
									else
									{
										if (this.type == 2777 || this.type == 2778 || this.type == 2779 || this.type == 2780 || this.type == 2781 || this.type == 2760 || this.type == 2761 || this.type == 2762 || this.type == 3524)
										{
											Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.4f, 0.16f, 0.36f);
											return;
										}
										if (this.type == 2772 || this.type == 2773 || this.type == 2774 || this.type == 2775 || this.type == 2776 || this.type == 2757 || this.type == 2758 || this.type == 2759 || this.type == 3523)
										{
											Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0f, 0.36f, 0.4f);
											return;
										}
										if (this.type == 2782 || this.type == 2783 || this.type == 2784 || this.type == 2785 || this.type == 2786 || this.type == 2763 || this.type == 2764 || this.type == 2765 || this.type == 3522)
										{
											Lighting.AddLight((int)((this.position.X + (float)(this.width / 2)) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.5f, 0.25f, 0.05f);
											return;
										}
										if (this.type == 3462 || this.type == 3463 || this.type == 3464 || this.type == 3465 || this.type == 3466 || this.type == 3381 || this.type == 3382 || this.type == 3383 || this.type == 3525)
										{
											Lighting.AddLight(base.Center, 0.3f, 0.3f, 0.2f);
											return;
										}
										if (this.type == 41)
										{
											if (!this.wet)
											{
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 1f, 0.75f, 0.55f);
												return;
											}
										}
										else if (this.type == 988)
										{
											if (!this.wet)
											{
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.35f, 0.65f, 1f);
												return;
											}
										}
										else
										{
											if (this.type == 1326)
											{
												Lighting.AddLight((int)base.Center.X / 16, (int)base.Center.Y / 16, 1f, 0.1f, 0.8f);
												return;
											}
											if (this.type == 5335)
											{
												Lighting.AddLight((int)base.Center.X / 16, (int)base.Center.Y / 16, 0.85f, 0.1f, 0.8f);
												return;
											}
											if (this.type >= 5140 && this.type <= 5146)
											{
												float num17 = 1f;
												float num18 = 1f;
												float num19 = 1f;
												switch (this.type)
												{
												case 5140:
													num17 *= 0.9f;
													num18 *= 0.8f;
													num19 *= 0.1f;
													break;
												case 5141:
													num17 *= 0.25f;
													num18 *= 0.1f;
													num19 *= 0f;
													break;
												case 5142:
													num17 *= 0f;
													num18 *= 0.25f;
													num19 *= 0f;
													break;
												case 5143:
													num17 *= 0f;
													num18 *= 0.16f;
													num19 *= 0.34f;
													break;
												case 5144:
													num17 *= 0.3f;
													num18 *= 0f;
													num19 *= 0.17f;
													break;
												case 5145:
													num17 *= 0.3f;
													num18 *= 0f;
													num19 *= 0.35f;
													break;
												case 5146:
													num17 *= (float)Main.DiscoR / 255f;
													num18 *= (float)Main.DiscoG / 255f;
													num19 *= (float)Main.DiscoB / 255f;
													break;
												}
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), num17, num18, num19);
												return;
											}
											if (this.type == 282)
											{
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.7f, 1f, 0.8f);
												return;
											}
											if (this.type == 286)
											{
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.7f, 0.8f, 1f);
												return;
											}
											if (this.type == 3112)
											{
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 1f, 0.6f, 0.85f);
												return;
											}
											if (this.type == 4776)
											{
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.7f, 0f, 1f);
												return;
											}
											if (this.type == 3002)
											{
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 1.05f, 0.95f, 0.55f);
												return;
											}
											if (this.type == 5643)
											{
												float r3 = (float)Main.DiscoR / 255f;
												float g3 = (float)Main.DiscoG / 255f;
												float b3 = (float)Main.DiscoB / 255f;
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), r3, g3, b3);
												return;
											}
											if (this.type == 331)
											{
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.55f, 0.75f, 0.6f);
												return;
											}
											if (this.type == 183)
											{
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.15f, 0.45f, 0.9f);
												return;
											}
											if (this.type == 75)
											{
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.8f, 0.7f, 0.1f);
												if (this.timeSinceItemSpawned % 12 == 0)
												{
													Dust dust = Dust.NewDustPerfect(base.Center + new Vector2(0f, (float)this.height * 0.2f) + Main.rand.NextVector2CircularEdge((float)this.width, (float)this.height * 0.6f) * (0.3f + Main.rand.NextFloat() * 0.5f), 228, new Vector2?(new Vector2(0f, -Main.rand.NextFloat() * 0.3f - 1.5f)), 127, default(Color), 1f);
													dust.scale = 0.5f;
													dust.fadeIn = 1.1f;
													dust.noGravity = true;
													dust.noLight = true;
													return;
												}
											}
											else if (ItemID.Sets.BossBag[this.type])
											{
												Lighting.AddLight((int)((this.position.X + (float)this.width) / 16f), (int)((this.position.Y + (float)(this.height / 2)) / 16f), 0.4f, 0.4f, 0.4f);
												if (this.timeSinceItemSpawned % 12 == 0)
												{
													Dust dust2 = Dust.NewDustPerfect(base.Center + new Vector2(0f, (float)this.height * -0.1f) + Main.rand.NextVector2CircularEdge((float)this.width * 0.6f, (float)this.height * 0.6f) * (0.3f + Main.rand.NextFloat() * 0.5f), 279, new Vector2?(new Vector2(0f, -Main.rand.NextFloat() * 0.3f - 1.5f)), 127, default(Color), 1f);
													dust2.scale = 0.5f;
													dust2.fadeIn = 1.1f;
													dust2.noGravity = true;
													dust2.noLight = true;
													dust2.alpha = 0;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x00032F1A File Offset: 0x0003111A
		public IEntitySource GetNPCSource_FromThis()
		{
			return new EntitySource_Parent(this);
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x00032F22 File Offset: 0x00031122
		public IEntitySource GetItemSource_Misc(int itemSourceId)
		{
			return new EntitySource_ByItemSourceId(this, itemSourceId);
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x004F08B4 File Offset: 0x004EEAB4
		public static void ShimmerEffect(Vector2 shimmerPositon)
		{
			if (Main.netMode == 2)
			{
				NetMessage.SendData(146, -1, -1, null, 0, shimmerPositon.X, shimmerPositon.Y, 0f, 0, 0, 0);
				return;
			}
			SoundEngine.PlaySound(SoundID.Item176, (int)shimmerPositon.X, (int)shimmerPositon.Y, 0f, 1f);
			for (int i = 0; i < 20; i++)
			{
				int num = Dust.NewDust(shimmerPositon, 1, 1, 309, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num].scale *= 1.2f;
				int num2 = Main.rand.Next(6);
				if (num2 == 0)
				{
					Main.dust[num].color = new Color(255, 255, 210);
				}
				else if (num2 == 1)
				{
					Main.dust[num].color = new Color(190, 245, 255);
				}
				else if (num2 == 2)
				{
					Main.dust[num].color = new Color(255, 150, 255);
				}
				else
				{
					Main.dust[num].color = new Color(190, 175, 255);
				}
			}
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x004F0A00 File Offset: 0x004EEC00
		public void GetShimmered()
		{
			int shimmerEquivalentType = this.inner.GetShimmerEquivalentType(false);
			int decraftingRecipeIndex = ShimmerTransforms.GetDecraftingRecipeIndex(this.inner.GetShimmerEquivalentType(true));
			int transformToItem = ShimmerTransforms.GetTransformToItem(shimmerEquivalentType);
			int makeNPC = (int)this.inner.makeNPC;
			if (ItemID.Sets.CommonCoin[shimmerEquivalentType])
			{
				if (shimmerEquivalentType == 72)
				{
					this.stack *= 100;
				}
				else if (shimmerEquivalentType == 73)
				{
					this.stack *= 10000;
				}
				else if (shimmerEquivalentType == 74)
				{
					if (this.stack > 1)
					{
						this.stack = 1;
					}
					this.stack *= 1000000;
				}
				Main.player[Main.myPlayer].AddCoinLuck(base.Center, this.stack);
				NetMessage.SendData(146, -1, -1, null, 1, base.Center.X, base.Center.Y, (float)this.stack, 0, 0, 0);
				this.type = 0;
				this.stack = 0;
			}
			else if (transformToItem > 0)
			{
				int stack = this.stack;
				this.inner.SetDefaults(transformToItem, null);
				this.stack = stack;
				this.shimmered = true;
			}
			else if (this.type == 4986)
			{
				if (NPC.unlockedSlimeRainbowSpawn)
				{
					return;
				}
				NPC.unlockedSlimeRainbowSpawn = true;
				NetMessage.SendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				int num = NPC.NewNPC(this.GetNPCSource_FromThis(), (int)base.Center.X + 4, (int)base.Center.Y, 681, 0, 0f, 0f, 0f, 0f, 255);
				if (num >= 0)
				{
					NPC npc = Main.npc[num];
					npc.velocity = this.velocity;
					npc.shimmerTransparency = 1f;
				}
				WorldGen.CheckAchievement_RealEstateAndTownSlimes();
				int stack2 = this.stack;
				this.stack = stack2 - 1;
				if (this.stack <= 0)
				{
					this.type = 0;
				}
			}
			else if (this.type == 560)
			{
				if (Main.slimeRain)
				{
					return;
				}
				Main.StartSlimeRain(true);
				int stack2 = this.stack;
				this.stack = stack2 - 1;
				if (this.stack <= 0)
				{
					this.type = 0;
				}
				else
				{
					this.shimmered = true;
				}
			}
			else if (makeNPC > 0)
			{
				int num2 = 50;
				int maxNPCs = Main.maxNPCs;
				int num3 = NPC.GetAvailableAmountOfNPCsToSpawnUpToSlot(this.stack, maxNPCs);
				while (num2 > 0 && num3 > 0 && this.stack > 0)
				{
					num2--;
					num3--;
					int stack2 = this.stack;
					this.stack = stack2 - 1;
					int num4;
					if (NPCID.Sets.ShimmerTransformToNPC[makeNPC] >= 0)
					{
						num4 = NPC.ReleaseNPC((int)base.Center.X, (int)base.Bottom.Y, NPCID.Sets.ShimmerTransformToNPC[makeNPC], 0, Main.myPlayer);
					}
					else
					{
						num4 = NPC.ReleaseNPC((int)base.Center.X, (int)base.Bottom.Y, makeNPC, this.inner.placeStyle, Main.myPlayer);
					}
					if (num4 >= 0)
					{
						Main.npc[num4].shimmerTransparency = 1f;
					}
				}
				this.shimmered = true;
				if (this.stack <= 0)
				{
					this.type = 0;
				}
			}
			else if (decraftingRecipeIndex >= 0)
			{
				int num5 = this.inner.FindDecraftAmount();
				Recipe recipe = Main.recipe[decraftingRecipeIndex];
				IEnumerable<Recipe.RequiredItemEntry> enumerable = recipe.requiredItemQuickLookup;
				if (recipe.customShimmerResults != null)
				{
					enumerable = from item in recipe.customShimmerResults
					select new Recipe.RequiredItemEntry
					{
						itemIdOrRecipeGroup = item.type,
						stack = item.stack
					};
				}
				int num6 = 0;
				foreach (Recipe.RequiredItemEntry requiredItemEntry in enumerable)
				{
					if (requiredItemEntry.itemIdOrRecipeGroup <= 0)
					{
						break;
					}
					int i = num5 * requiredItemEntry.stack;
					int num7 = requiredItemEntry.IsRecipeGroup ? requiredItemEntry.RecipeGroup.DecraftItemId : requiredItemEntry.itemIdOrRecipeGroup;
					if (recipe.alchemy)
					{
						for (int j = i; j > 0; j--)
						{
							if (Main.rand.Next(3) == 0)
							{
								i--;
							}
						}
					}
					while (i > 0)
					{
						int num8 = Math.Min(i, ContentSamples.ItemsByType[num7].maxStack);
						i -= num8;
						this.SpawnShimmeredItem(num6++, num7, num8);
					}
				}
				this.stack -= num5 * recipe.createItem.stack;
				if (this.stack <= 0)
				{
					this.stack = 0;
					this.type = 0;
				}
			}
			if (this.stack > 0)
			{
				this.shimmerTime = 1f;
			}
			else
			{
				this.shimmerTime = 0f;
			}
			this.shimmerWet = true;
			this.wet = true;
			this.velocity *= 0.1f;
			WorldItem.ShimmerEffect(base.Center);
			this.SyncItem();
			AchievementsHelper.NotifyProgressionEvent(27);
			if (this.stack == 0)
			{
				this.TurnToAir();
			}
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x004F0F28 File Offset: 0x004EF128
		private static void SyncItemsInSection(int toClient, Point sectionCoordinates)
		{
			Rectangle rectangle = new Rectangle(sectionCoordinates.X * 200 * 16, sectionCoordinates.Y * 150 * 16, 3200, 2400);
			rectangle.Inflate(16, 16);
			for (int i = 0; i < 400; i++)
			{
				WorldItem worldItem = Main.item[i];
				if (worldItem.active && rectangle.Contains(worldItem.Center.ToPoint()))
				{
					NetMessage.SendData(160, toClient, -1, null, i, 0f, 0f, 0f, 0, 0, 0);
				}
			}
		}

		// Token: 0x04001468 RID: 5224
		public int playerIndexTheItemIsReservedFor;

		// Token: 0x04001469 RID: 5225
		public int timeSinceTheItemHasBeenReservedForSomeone;

		// Token: 0x0400146A RID: 5226
		public int timeToKeepReservation;

		// Token: 0x0400146B RID: 5227
		public int grabDelayPlayer;

		// Token: 0x0400146C RID: 5228
		public int grabDelayTime;

		// Token: 0x0400146D RID: 5229
		public int enemyGrabDelayTime;

		// Token: 0x0400146E RID: 5230
		public static readonly int DefaultGrabDelay = 100;

		// Token: 0x0400146F RID: 5231
		public bool shimmered;

		// Token: 0x04001470 RID: 5232
		public float shimmerTime;

		// Token: 0x04001471 RID: 5233
		public bool instanced;

		// Token: 0x04001472 RID: 5234
		public int timeSinceItemSpawned;

		// Token: 0x04001473 RID: 5235
		public bool beingGrabbed;

		// Token: 0x04001474 RID: 5236
		public bool onConveyor;
	}
}
