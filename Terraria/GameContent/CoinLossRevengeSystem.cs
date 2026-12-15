using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent
{
	// Token: 0x0200058D RID: 1421
	public class CoinLossRevengeSystem
	{
		// Token: 0x06003217 RID: 12823 RVA: 0x005CCAC4 File Offset: 0x005CACC4
		public void AddMarkerFromReader(BinaryReader reader)
		{
			int uniqueID = reader.ReadInt32();
			Vector2 coords = reader.ReadVector2();
			int npcNetId = reader.ReadInt32();
			float npcHPPercent = reader.ReadSingle();
			int npcType = reader.ReadInt32();
			int npcAiStyle = reader.ReadInt32();
			int coinValue = reader.ReadInt32();
			float baseValue = reader.ReadSingle();
			bool spawnedFromStatue = reader.ReadBoolean();
			CoinLossRevengeSystem.RevengeMarker marker = new CoinLossRevengeSystem.RevengeMarker(coords, npcNetId, npcHPPercent, npcType, npcAiStyle, coinValue, baseValue, spawnedFromStatue, this._gameTime, uniqueID);
			this.AddMarker(marker);
		}

		// Token: 0x06003218 RID: 12824 RVA: 0x005CCB34 File Offset: 0x005CAD34
		private void AddMarker(CoinLossRevengeSystem.RevengeMarker marker)
		{
			object markersLock = this._markersLock;
			lock (markersLock)
			{
				this._markers.Add(marker);
			}
		}

		// Token: 0x06003219 RID: 12825 RVA: 0x005CCB7C File Offset: 0x005CAD7C
		public void DestroyMarker(int markerUniqueID)
		{
			object markersLock = this._markersLock;
			lock (markersLock)
			{
				this._markers.RemoveAll((CoinLossRevengeSystem.RevengeMarker x) => x.UniqueID == markerUniqueID);
			}
		}

		// Token: 0x0600321A RID: 12826 RVA: 0x005CCBDC File Offset: 0x005CADDC
		public CoinLossRevengeSystem()
		{
			this._markers = new List<CoinLossRevengeSystem.RevengeMarker>();
		}

		// Token: 0x0600321B RID: 12827 RVA: 0x005CCBFC File Offset: 0x005CADFC
		public void CacheEnemy(NPC npc)
		{
			if (npc.boss || (npc.realLife != -1 && npc.realLife != npc.whoAmI) || npc.rarity > 0 || npc.extraValue < CoinLossRevengeSystem.MinimumCoinsForCaching)
			{
				return;
			}
			if (npc.position.X < Main.leftWorld + 640f + 16f || npc.position.X + (float)npc.width > Main.rightWorld - 640f - 32f || npc.position.Y < Main.topWorld + 640f + 16f || npc.position.Y > Main.bottomWorld - 640f - 32f - (float)npc.height)
			{
				return;
			}
			int num = npc.netID;
			int num2;
			if (NPCID.Sets.RespawnEnemyID.TryGetValue(num, out num2))
			{
				num = num2;
			}
			if (num == 0)
			{
				return;
			}
			CoinLossRevengeSystem.RevengeMarker marker = new CoinLossRevengeSystem.RevengeMarker(npc.Center, num, npc.GetLifePercent(), npc.type, npc.aiStyle, npc.extraValue, npc.value, npc.SpawnedFromStatue, this._gameTime, -1);
			this.AddMarker(marker);
			if (Main.netMode == 2)
			{
				NetMessage.SendCoinLossRevengeMarker(marker, -1, -1);
			}
			if (CoinLossRevengeSystem.DisplayCaching)
			{
				Main.NewText("Cached " + npc.GivenOrTypeName, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x005CCD60 File Offset: 0x005CAF60
		public void Reset()
		{
			object markersLock = this._markersLock;
			lock (markersLock)
			{
				this._markers.Clear();
			}
			this._gameTime = 0;
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x005CCDAC File Offset: 0x005CAFAC
		public void Update()
		{
			this._gameTime++;
			if (Main.netMode == 1 && this._gameTime % 60 == 0)
			{
				this.RemoveExpiredOrInvalidMarkers();
			}
		}

		// Token: 0x0600321E RID: 12830 RVA: 0x005CCDD8 File Offset: 0x005CAFD8
		public void CheckRespawns()
		{
			object markersLock = this._markersLock;
			lock (markersLock)
			{
				if (this._markers.Count == 0)
				{
					return;
				}
			}
			List<Tuple<int, Rectangle, Rectangle>> list = new List<Tuple<int, Rectangle, Rectangle>>();
			for (int i = 0; i < 255; i++)
			{
				Player player = Main.player[i];
				if (player.active && !player.dead)
				{
					list.Add(Tuple.Create<int, Rectangle, Rectangle>(i, Utils.CenteredRectangle(player.Center, CoinLossRevengeSystem._playerBoxSizeInner), Utils.CenteredRectangle(player.Center, CoinLossRevengeSystem._playerBoxSizeOuter)));
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			this.RemoveExpiredOrInvalidMarkers();
			markersLock = this._markersLock;
			lock (markersLock)
			{
				List<CoinLossRevengeSystem.RevengeMarker> list2 = new List<CoinLossRevengeSystem.RevengeMarker>();
				for (int j = 0; j < this._markers.Count; j++)
				{
					CoinLossRevengeSystem.RevengeMarker revengeMarker = this._markers[j];
					bool flag2 = false;
					Tuple<int, Rectangle, Rectangle> tuple = null;
					foreach (Tuple<int, Rectangle, Rectangle> tuple2 in list)
					{
						if (revengeMarker.Intersects(tuple2.Item2, tuple2.Item3))
						{
							tuple = tuple2;
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						revengeMarker.SetRespawnAttemptLock(false);
					}
					else if (!revengeMarker.RespawnAttemptLocked)
					{
						revengeMarker.SetRespawnAttemptLock(true);
						if (revengeMarker.WouldNPCBeDiscouraged(Main.player[tuple.Item1]))
						{
							revengeMarker.SetToExpire();
						}
						else
						{
							revengeMarker.SpawnEnemy();
							list2.Add(revengeMarker);
							if (Main.dedServ)
							{
								NetMessage.SendData(127, -1, -1, null, revengeMarker.UniqueID, 0f, 0f, 0f, 0, 0, 0);
							}
						}
					}
				}
				this._markers = this._markers.Except(list2).ToList<CoinLossRevengeSystem.RevengeMarker>();
			}
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x005CD004 File Offset: 0x005CB204
		private void RemoveExpiredOrInvalidMarkers()
		{
			object markersLock = this._markersLock;
			lock (markersLock)
			{
				IEnumerable<CoinLossRevengeSystem.RevengeMarker> enumerable = from x in this._markers
				where x.IsExpired(this._gameTime)
				select x;
				IEnumerable<CoinLossRevengeSystem.RevengeMarker> enumerable2 = from x in this._markers
				where x.IsInvalid()
				select x;
				this._markers.RemoveAll((CoinLossRevengeSystem.RevengeMarker x) => x.IsInvalid());
				this._markers.RemoveAll((CoinLossRevengeSystem.RevengeMarker x) => x.IsExpired(this._gameTime));
				if (Main.dedServ)
				{
					foreach (CoinLossRevengeSystem.RevengeMarker revengeMarker in enumerable)
					{
						NetMessage.SendData(127, -1, -1, null, revengeMarker.UniqueID, 0f, 0f, 0f, 0, 0, 0);
					}
					foreach (CoinLossRevengeSystem.RevengeMarker revengeMarker2 in enumerable2)
					{
						NetMessage.SendData(127, -1, -1, null, revengeMarker2.UniqueID, 0f, 0f, 0f, 0, 0, 0);
					}
				}
			}
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x005CD1A4 File Offset: 0x005CB3A4
		public CoinLossRevengeSystem.RevengeMarker DrawMapIcons(SpriteBatch spriteBatch, Vector2 mapTopLeft, Vector2 mapX2Y2AndOff, Rectangle? mapRect, float mapScale, float drawScale, ref string unused)
		{
			CoinLossRevengeSystem.RevengeMarker result = null;
			object markersLock = this._markersLock;
			lock (markersLock)
			{
				foreach (CoinLossRevengeSystem.RevengeMarker revengeMarker in this._markers)
				{
					if (revengeMarker.DrawMapIcon(spriteBatch, mapTopLeft, mapX2Y2AndOff, mapRect, mapScale, drawScale, this._gameTime))
					{
						result = revengeMarker;
					}
				}
			}
			return result;
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x005CD238 File Offset: 0x005CB438
		public void SendAllMarkersToPlayer(int plr)
		{
			object markersLock = this._markersLock;
			lock (markersLock)
			{
				foreach (CoinLossRevengeSystem.RevengeMarker marker in this._markers)
				{
					NetMessage.SendCoinLossRevengeMarker(marker, plr, -1);
				}
			}
		}

		// Token: 0x04006199 RID: 24985
		public static bool DisplayCaching = false;

		// Token: 0x0400619A RID: 24986
		public static int MinimumCoinsForCaching = Item.buyPrice(0, 0, 10, 0);

		// Token: 0x0400619B RID: 24987
		private const int PLAYER_BOX_WIDTH_INNER = 1968;

		// Token: 0x0400619C RID: 24988
		private const int PLAYER_BOX_HEIGHT_INNER = 1200;

		// Token: 0x0400619D RID: 24989
		private const int PLAYER_BOX_WIDTH_OUTER = 2608;

		// Token: 0x0400619E RID: 24990
		private const int PLAYER_BOX_HEIGHT_OUTER = 1840;

		// Token: 0x0400619F RID: 24991
		private static readonly Vector2 _playerBoxSizeInner = new Vector2(1968f, 1200f);

		// Token: 0x040061A0 RID: 24992
		private static readonly Vector2 _playerBoxSizeOuter = new Vector2(2608f, 1840f);

		// Token: 0x040061A1 RID: 24993
		private List<CoinLossRevengeSystem.RevengeMarker> _markers;

		// Token: 0x040061A2 RID: 24994
		private readonly object _markersLock = new object();

		// Token: 0x040061A3 RID: 24995
		private int _gameTime;

		// Token: 0x0200058E RID: 1422
		public class RevengeMarker
		{
			// Token: 0x06003225 RID: 12837 RVA: 0x005CD301 File Offset: 0x005CB501
			public void SetToExpire()
			{
				this._forceExpire = true;
			}

			// Token: 0x17000438 RID: 1080
			// (get) Token: 0x06003226 RID: 12838 RVA: 0x005CD30A File Offset: 0x005CB50A
			public bool RespawnAttemptLocked
			{
				get
				{
					return this._attemptedRespawn;
				}
			}

			// Token: 0x06003227 RID: 12839 RVA: 0x005CD312 File Offset: 0x005CB512
			public void SetRespawnAttemptLock(bool state)
			{
				this._attemptedRespawn = state;
			}

			// Token: 0x06003228 RID: 12840 RVA: 0x005CD31C File Offset: 0x005CB51C
			public RevengeMarker(Vector2 coords, int npcNetId, float npcHPPercent, int npcType, int npcAiStyle, int coinValue, float baseValue, bool spawnedFromStatue, int gameTime, int uniqueID = -1)
			{
				this._location = coords;
				this._npcNetID = npcNetId;
				this._npcHPPercent = npcHPPercent;
				this._npcTypeAgainstDiscouragement = npcType;
				this._npcAIStyleAgainstDiscouragement = npcAiStyle;
				this._coinsValue = coinValue;
				this._baseValue = baseValue;
				this._spawnedFromStatue = spawnedFromStatue;
				this._hitbox = Utils.CenteredRectangle(this._location, CoinLossRevengeSystem.RevengeMarker.EnemyBoxSize);
				this._expirationTime = this.CalculateExpirationTime(gameTime, coinValue);
				if (uniqueID == -1)
				{
					this._uniqueID = CoinLossRevengeSystem.RevengeMarker._uniqueIDCounter++;
					return;
				}
				this._uniqueID = uniqueID;
			}

			// Token: 0x06003229 RID: 12841 RVA: 0x005CD3B4 File Offset: 0x005CB5B4
			public bool IsInvalid()
			{
				int npcinvasionGroup = NPC.GetNPCInvasionGroup(this._npcTypeAgainstDiscouragement);
				switch (npcinvasionGroup)
				{
				case -3:
					return !DD2Event.Ongoing;
				case -2:
					return !Main.pumpkinMoon || Main.dayTime;
				case -1:
					return !Main.snowMoon || Main.dayTime;
				case 1:
				case 2:
				case 3:
				case 4:
					return npcinvasionGroup != Main.invasionType;
				}
				int npcTypeAgainstDiscouragement = this._npcTypeAgainstDiscouragement;
				if (npcTypeAgainstDiscouragement <= 166)
				{
					if (npcTypeAgainstDiscouragement - 158 > 1 && npcTypeAgainstDiscouragement != 162 && npcTypeAgainstDiscouragement != 166)
					{
						return false;
					}
				}
				else if (npcTypeAgainstDiscouragement != 251 && npcTypeAgainstDiscouragement != 253)
				{
					switch (npcTypeAgainstDiscouragement)
					{
					case 460:
					case 461:
					case 462:
					case 463:
					case 466:
					case 467:
					case 468:
					case 469:
					case 477:
					case 478:
					case 479:
						break;
					case 464:
					case 465:
					case 470:
					case 471:
					case 472:
					case 473:
					case 474:
					case 475:
					case 476:
						return false;
					default:
						return false;
					}
				}
				if (!Main.eclipse || !Main.dayTime)
				{
					return true;
				}
				return false;
			}

			// Token: 0x0600322A RID: 12842 RVA: 0x005CD4D8 File Offset: 0x005CB6D8
			public bool IsExpired(int gameTime)
			{
				return this._forceExpire || this._expirationTime <= gameTime;
			}

			// Token: 0x0600322B RID: 12843 RVA: 0x005CD4F0 File Offset: 0x005CB6F0
			private int CalculateExpirationTime(int gameCacheTime, int coinValue)
			{
				int num;
				if (coinValue < CoinLossRevengeSystem.RevengeMarker._expirationCompSilver)
				{
					num = (int)MathHelper.Lerp(0f, 3600f, Utils.GetLerpValue((float)CoinLossRevengeSystem.RevengeMarker._expirationCompCopper, (float)CoinLossRevengeSystem.RevengeMarker._expirationCompSilver, (float)coinValue, false));
				}
				else if (coinValue < CoinLossRevengeSystem.RevengeMarker._expirationCompGold)
				{
					num = (int)MathHelper.Lerp(36000f, 108000f, Utils.GetLerpValue((float)CoinLossRevengeSystem.RevengeMarker._expirationCompSilver, (float)CoinLossRevengeSystem.RevengeMarker._expirationCompGold, (float)coinValue, false));
				}
				else if (coinValue < CoinLossRevengeSystem.RevengeMarker._expirationCompPlat)
				{
					num = (int)MathHelper.Lerp(108000f, 216000f, Utils.GetLerpValue((float)CoinLossRevengeSystem.RevengeMarker._expirationCompSilver, (float)CoinLossRevengeSystem.RevengeMarker._expirationCompGold, (float)coinValue, false));
				}
				else
				{
					num = 432000;
				}
				num += 18000;
				return gameCacheTime + num;
			}

			// Token: 0x0600322C RID: 12844 RVA: 0x005CD59D File Offset: 0x005CB79D
			public bool Intersects(Rectangle rectInner, Rectangle rectOuter)
			{
				return rectOuter.Intersects(this._hitbox);
			}

			// Token: 0x0600322D RID: 12845 RVA: 0x005CD5AC File Offset: 0x005CB7AC
			public void SpawnEnemy()
			{
				int num = NPC.NewNPC(new EntitySource_RevengeSystem(), (int)this._location.X, (int)this._location.Y, this._npcNetID, 0, 0f, 0f, 0f, 0f, 255);
				NPC npc = Main.npc[num];
				npc.Center = this._location;
				if (this._npcNetID < 0)
				{
					npc.SetDefaults(this._npcNetID, default(NPCSpawnParams));
				}
				int num2;
				if (NPCID.Sets.SpecialSpawningRules.TryGetValue(this._npcNetID, out num2) && num2 == 0)
				{
					Point point = npc.position.ToTileCoordinates();
					npc.ai[0] = (float)point.X;
					npc.ai[1] = (float)point.Y;
					npc.netUpdate = true;
				}
				npc.timeLeft += 3600;
				npc.extraValue = this._coinsValue;
				npc.value = this._baseValue;
				npc.SpawnedFromStatue = this._spawnedFromStatue;
				float num3 = Math.Max(0.5f, this._npcHPPercent);
				npc.life = (int)((float)npc.lifeMax * num3);
				if (num < Main.maxNPCs)
				{
					if (Main.netMode == 0)
					{
						npc.moneyPing(this._location);
					}
					else
					{
						NetMessage.SendData(23, -1, -1, null, num, 0f, 0f, 0f, 0, 0, 0);
						NetMessage.SendData(92, -1, -1, null, num, (float)this._coinsValue, this._location.X, this._location.Y, 0, 0, 0);
					}
				}
				if (CoinLossRevengeSystem.DisplayCaching)
				{
					Main.NewText("Spawned " + npc.GivenOrTypeName, byte.MaxValue, byte.MaxValue, byte.MaxValue);
				}
			}

			// Token: 0x0600322E RID: 12846 RVA: 0x005CD764 File Offset: 0x005CB964
			public bool WouldNPCBeDiscouraged(Player playerTarget)
			{
				int num;
				switch (this._npcAIStyleAgainstDiscouragement)
				{
				case 2:
					return NPC.DespawnEncouragement_AIStyle2_FloatingEye_IsDiscouraged(this._npcTypeAgainstDiscouragement, playerTarget.position, 255);
				case 3:
					return !NPC.DespawnEncouragement_AIStyle3_Fighters_NotDiscouraged(this._npcTypeAgainstDiscouragement, playerTarget.position, null);
				case 6:
				{
					bool flag = false;
					num = this._npcTypeAgainstDiscouragement;
					if (num <= 95)
					{
						if (num != 10 && num != 39 && num != 95)
						{
							goto IL_97;
						}
					}
					else if (num != 117 && num != 510)
					{
						if (num == 513)
						{
							flag = !playerTarget.ZoneUndergroundDesert;
							goto IL_97;
						}
						goto IL_97;
					}
					flag = true;
					IL_97:
					return flag && (double)playerTarget.position.Y < Main.worldSurface * 16.0;
				}
				}
				num = this._npcNetID;
				if (num != 253)
				{
					return num == 490 && Main.dayTime;
				}
				return !Main.eclipse;
			}

			// Token: 0x0600322F RID: 12847 RVA: 0x005CD854 File Offset: 0x005CBA54
			public bool DrawMapIcon(SpriteBatch spriteBatch, Vector2 mapTopLeft, Vector2 mapX2Y2AndOff, Rectangle? mapRect, float mapScale, float drawScale, int gameTime)
			{
				Vector2 vector = this._location / 16f - mapTopLeft;
				vector *= mapScale;
				vector += mapX2Y2AndOff;
				if (mapRect != null && !mapRect.Value.Contains(vector.ToPoint()))
				{
					return false;
				}
				Texture2D value = TextureAssets.MapDeath.Value;
				if (this._coinsValue < 100)
				{
					value = TextureAssets.Coin[0].Value;
				}
				else if (this._coinsValue < 10000)
				{
					value = TextureAssets.Coin[1].Value;
				}
				else if (this._coinsValue < 1000000)
				{
					value = TextureAssets.Coin[2].Value;
				}
				else
				{
					value = TextureAssets.Coin[3].Value;
				}
				Rectangle rectangle = value.Frame(1, 8, 0, 0, 0, 0);
				spriteBatch.Draw(value, vector, new Rectangle?(rectangle), Color.White, 0f, rectangle.Size() / 2f, drawScale, SpriteEffects.None, 0f);
				return Utils.CenteredRectangle(vector, rectangle.Size() * drawScale).Contains(Main.MouseScreen.ToPoint());
			}

			// Token: 0x06003230 RID: 12848 RVA: 0x005CD978 File Offset: 0x005CBB78
			public void UseMouseOver(SpriteBatch spriteBatch, ref string mouseTextString, float drawScale = 1f)
			{
				mouseTextString = "";
				Vector2 vector = Main.MouseScreen / drawScale + new Vector2(-28f) + new Vector2(4f, 0f);
				ItemSlot.DrawMoney(spriteBatch, "", vector.X, vector.Y, Utils.CoinsSplit((long)this._coinsValue), true, false);
			}

			// Token: 0x17000439 RID: 1081
			// (get) Token: 0x06003231 RID: 12849 RVA: 0x005CD9E0 File Offset: 0x005CBBE0
			public int UniqueID
			{
				get
				{
					return this._uniqueID;
				}
			}

			// Token: 0x06003232 RID: 12850 RVA: 0x005CD9E8 File Offset: 0x005CBBE8
			public void WriteSelfTo(BinaryWriter writer)
			{
				writer.Write(this._uniqueID);
				writer.WriteVector2(this._location);
				writer.Write(this._npcNetID);
				writer.Write(this._npcHPPercent);
				writer.Write(this._npcTypeAgainstDiscouragement);
				writer.Write(this._npcAIStyleAgainstDiscouragement);
				writer.Write(this._coinsValue);
				writer.Write(this._baseValue);
				writer.Write(this._spawnedFromStatue);
			}

			// Token: 0x040061A4 RID: 24996
			private static int _uniqueIDCounter = 0;

			// Token: 0x040061A5 RID: 24997
			private static readonly int _expirationCompCopper = Item.buyPrice(0, 0, 0, 1);

			// Token: 0x040061A6 RID: 24998
			private static readonly int _expirationCompSilver = Item.buyPrice(0, 0, 1, 0);

			// Token: 0x040061A7 RID: 24999
			private static readonly int _expirationCompGold = Item.buyPrice(0, 1, 0, 0);

			// Token: 0x040061A8 RID: 25000
			private static readonly int _expirationCompPlat = Item.buyPrice(1, 0, 0, 0);

			// Token: 0x040061A9 RID: 25001
			private const int ONE_MINUTE = 3600;

			// Token: 0x040061AA RID: 25002
			private const int ENEMY_BOX_WIDTH = 2160;

			// Token: 0x040061AB RID: 25003
			private const int ENEMY_BOX_HEIGHT = 1440;

			// Token: 0x040061AC RID: 25004
			public static readonly Vector2 EnemyBoxSize = new Vector2(2160f, 1440f);

			// Token: 0x040061AD RID: 25005
			private readonly Vector2 _location;

			// Token: 0x040061AE RID: 25006
			private readonly Rectangle _hitbox;

			// Token: 0x040061AF RID: 25007
			private readonly int _npcNetID;

			// Token: 0x040061B0 RID: 25008
			private readonly float _npcHPPercent;

			// Token: 0x040061B1 RID: 25009
			private readonly float _baseValue;

			// Token: 0x040061B2 RID: 25010
			private readonly int _coinsValue;

			// Token: 0x040061B3 RID: 25011
			private readonly int _npcTypeAgainstDiscouragement;

			// Token: 0x040061B4 RID: 25012
			private readonly int _npcAIStyleAgainstDiscouragement;

			// Token: 0x040061B5 RID: 25013
			private readonly int _expirationTime;

			// Token: 0x040061B6 RID: 25014
			private readonly bool _spawnedFromStatue;

			// Token: 0x040061B7 RID: 25015
			private readonly int _uniqueID;

			// Token: 0x040061B8 RID: 25016
			private bool _forceExpire;

			// Token: 0x040061B9 RID: 25017
			private bool _attemptedRespawn;
		}
	}
}
