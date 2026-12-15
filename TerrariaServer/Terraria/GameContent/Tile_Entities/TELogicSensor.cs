using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020006EA RID: 1770
	public class TELogicSensor : TileEntityType<TELogicSensor>
	{
		// Token: 0x06003D50 RID: 15696 RVA: 0x006268CB File Offset: 0x00624ACB
		public override void RegisterTileEntityID(int assignedID)
		{
			base.RegisterTileEntityID(assignedID);
			TileEntity._UpdateStart += TELogicSensor.UpdateStartInternal;
			TileEntity._UpdateEnd += TELogicSensor.UpdateEndInternal;
		}

		// Token: 0x06003D51 RID: 15697 RVA: 0x006268F6 File Offset: 0x00624AF6
		public override void OnPlaced()
		{
			this.FigureCheckState();
		}

		// Token: 0x06003D52 RID: 15698 RVA: 0x006268FE File Offset: 0x00624AFE
		public override bool IsTileValidForEntity(int x, int y)
		{
			return TELogicSensor.ValidTile(x, y);
		}

		// Token: 0x06003D53 RID: 15699 RVA: 0x00626907 File Offset: 0x00624B07
		private static void UpdateStartInternal()
		{
			TELogicSensor.inUpdateLoop = true;
			TELogicSensor.markedIDsForRemoval.Clear();
			TELogicSensor.playerBox.Clear();
			TELogicSensor.playerBoxFilled = false;
			TELogicSensor.FillPlayerHitboxes();
		}

		// Token: 0x06003D54 RID: 15700 RVA: 0x00626930 File Offset: 0x00624B30
		private static void FillPlayerHitboxes()
		{
			if (!TELogicSensor.playerBoxFilled)
			{
				for (int i = 0; i < 255; i++)
				{
					Player player = Main.player[i];
					if (player.active && !player.dead && !player.ghost)
					{
						TELogicSensor.playerBox[i] = player.getRect();
					}
				}
				TELogicSensor.playerBoxFilled = true;
			}
		}

		// Token: 0x06003D55 RID: 15701 RVA: 0x0062698C File Offset: 0x00624B8C
		private static void UpdateEndInternal()
		{
			TELogicSensor.inUpdateLoop = false;
			foreach (Tuple<Point16, bool> tuple in TELogicSensor.tripPoints)
			{
				Wiring.blockPlayerTeleportationForOneIteration = tuple.Item2;
				Wiring.HitSwitch((int)tuple.Item1.X, (int)tuple.Item1.Y);
				if (Main.netMode == 2)
				{
					NetMessage.SendData(59, -1, -1, null, (int)tuple.Item1.X, (float)tuple.Item1.Y, 0f, 0f, 0, 0, 0);
				}
			}
			Wiring.blockPlayerTeleportationForOneIteration = false;
			TELogicSensor.tripPoints.Clear();
			using (List<int>.Enumerator enumerator2 = TELogicSensor.markedIDsForRemoval.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					TELogicSensor entity;
					if (TileEntity.TryGet<TELogicSensor>(enumerator2.Current, out entity))
					{
						TileEntity.Remove(entity, false);
					}
				}
			}
			TELogicSensor.markedIDsForRemoval.Clear();
		}

		// Token: 0x06003D56 RID: 15702 RVA: 0x00626A9C File Offset: 0x00624C9C
		public override void Update()
		{
			bool state = TELogicSensor.GetState((int)this.Position.X, (int)this.Position.Y, this.logicCheck, this);
			TELogicSensor.LogicCheckType logicCheckType = this.logicCheck;
			if (logicCheckType - TELogicSensor.LogicCheckType.Day > 1)
			{
				if (logicCheckType - TELogicSensor.LogicCheckType.PlayerAbove > 4)
				{
					return;
				}
				if (this.On != state)
				{
					this.ChangeState(state, true);
				}
			}
			else
			{
				if (!this.On && state)
				{
					this.ChangeState(true, true);
				}
				if (this.On && !state)
				{
					this.ChangeState(false, false);
					return;
				}
			}
		}

		// Token: 0x06003D57 RID: 15703 RVA: 0x00626B1C File Offset: 0x00624D1C
		public void ChangeState(bool onState, bool TripWire)
		{
			if (onState != this.On && !TELogicSensor.SanityCheck((int)this.Position.X, (int)this.Position.Y))
			{
				return;
			}
			Main.tile[(int)this.Position.X, (int)this.Position.Y].frameX = (onState ? 18 : 0);
			this.On = onState;
			if (Main.netMode == 2)
			{
				NetMessage.SendTileSquare(-1, (int)this.Position.X, (int)this.Position.Y, TileChangeType.None);
			}
			if (TripWire && Main.netMode != 1)
			{
				TELogicSensor.tripPoints.Add(Tuple.Create<Point16, bool>(this.Position, this.logicCheck == TELogicSensor.LogicCheckType.PlayerAbove));
			}
		}

		// Token: 0x06003D58 RID: 15704 RVA: 0x00626BD4 File Offset: 0x00624DD4
		public static bool ValidTile(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 423 && Main.tile[x, y].frameY % 18 == 0 && Main.tile[x, y].frameX % 18 == 0;
		}

		// Token: 0x06003D59 RID: 15705 RVA: 0x00626C3B File Offset: 0x00624E3B
		public TELogicSensor()
		{
			this.logicCheck = TELogicSensor.LogicCheckType.None;
			this.On = false;
			this.RequiresUpdates = true;
		}

		// Token: 0x06003D5A RID: 15706 RVA: 0x00626C58 File Offset: 0x00624E58
		public static TELogicSensor.LogicCheckType FigureCheckType(int x, int y, out bool on)
		{
			on = false;
			if (!WorldGen.InWorld(x, y, 0))
			{
				return TELogicSensor.LogicCheckType.None;
			}
			Tile tile = Main.tile[x, y];
			if (tile == null)
			{
				return TELogicSensor.LogicCheckType.None;
			}
			TELogicSensor.LogicCheckType logicCheckType = TELogicSensor.LogicCheckType.None;
			switch (tile.frameY / 18)
			{
			case 0:
				logicCheckType = TELogicSensor.LogicCheckType.Day;
				break;
			case 1:
				logicCheckType = TELogicSensor.LogicCheckType.Night;
				break;
			case 2:
				logicCheckType = TELogicSensor.LogicCheckType.PlayerAbove;
				break;
			case 3:
				logicCheckType = TELogicSensor.LogicCheckType.Water;
				break;
			case 4:
				logicCheckType = TELogicSensor.LogicCheckType.Lava;
				break;
			case 5:
				logicCheckType = TELogicSensor.LogicCheckType.Honey;
				break;
			case 6:
				logicCheckType = TELogicSensor.LogicCheckType.Liquid;
				break;
			}
			on = TELogicSensor.GetState(x, y, logicCheckType, null);
			return logicCheckType;
		}

		// Token: 0x06003D5B RID: 15707 RVA: 0x00626CDC File Offset: 0x00624EDC
		public static bool GetState(int x, int y, TELogicSensor.LogicCheckType type, TELogicSensor instance = null)
		{
			switch (type)
			{
			case TELogicSensor.LogicCheckType.Day:
				return Main.dayTime;
			case TELogicSensor.LogicCheckType.Night:
				return !Main.dayTime;
			case TELogicSensor.LogicCheckType.PlayerAbove:
			{
				bool result = false;
				Rectangle value = new Rectangle(x * 16 - 32 - 1, y * 16 - 160 - 1, 82, 162);
				foreach (KeyValuePair<int, Rectangle> keyValuePair in TELogicSensor.playerBox)
				{
					if (keyValuePair.Value.Intersects(value))
					{
						result = true;
						break;
					}
				}
				return result;
			}
			case TELogicSensor.LogicCheckType.Water:
			case TELogicSensor.LogicCheckType.Lava:
			case TELogicSensor.LogicCheckType.Honey:
			case TELogicSensor.LogicCheckType.Liquid:
			{
				if (instance == null)
				{
					return false;
				}
				Tile tile = Main.tile[x, y];
				bool flag = true;
				if (tile == null || tile.liquid == 0)
				{
					flag = false;
				}
				if (!tile.lava() && type == TELogicSensor.LogicCheckType.Lava)
				{
					flag = false;
				}
				if (!tile.honey() && type == TELogicSensor.LogicCheckType.Honey)
				{
					flag = false;
				}
				if ((tile.honey() || tile.lava() || tile.shimmer()) && type == TELogicSensor.LogicCheckType.Water)
				{
					flag = false;
				}
				if (!flag && instance.On)
				{
					if (instance.CountedData == 0)
					{
						instance.CountedData = 15;
					}
					else if (instance.CountedData > 0)
					{
						instance.CountedData--;
					}
					flag = (instance.CountedData > 0);
				}
				return flag;
			}
			default:
				return false;
			}
		}

		// Token: 0x06003D5C RID: 15708 RVA: 0x00626E4C File Offset: 0x0062504C
		public void FigureCheckState()
		{
			this.logicCheck = TELogicSensor.FigureCheckType((int)this.Position.X, (int)this.Position.Y, out this.On);
			TELogicSensor.GetFrame((int)this.Position.X, (int)this.Position.Y, this.logicCheck, this.On);
		}

		// Token: 0x06003D5D RID: 15709 RVA: 0x00626EA8 File Offset: 0x006250A8
		public static void GetFrame(int x, int y, TELogicSensor.LogicCheckType type, bool on)
		{
			Main.tile[x, y].frameX = (on ? 18 : 0);
			switch (type)
			{
			case TELogicSensor.LogicCheckType.Day:
				Main.tile[x, y].frameY = 0;
				return;
			case TELogicSensor.LogicCheckType.Night:
				Main.tile[x, y].frameY = 18;
				return;
			case TELogicSensor.LogicCheckType.PlayerAbove:
				Main.tile[x, y].frameY = 36;
				return;
			case TELogicSensor.LogicCheckType.Water:
				Main.tile[x, y].frameY = 54;
				return;
			case TELogicSensor.LogicCheckType.Lava:
				Main.tile[x, y].frameY = 72;
				return;
			case TELogicSensor.LogicCheckType.Honey:
				Main.tile[x, y].frameY = 90;
				return;
			case TELogicSensor.LogicCheckType.Liquid:
				Main.tile[x, y].frameY = 108;
				return;
			default:
				Main.tile[x, y].frameY = 0;
				return;
			}
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x00626F95 File Offset: 0x00625195
		public static bool SanityCheck(int x, int y)
		{
			if (!Main.tile[x, y].active() || Main.tile[x, y].type != 423)
			{
				TELogicSensor.Kill(x, y);
				return false;
			}
			return true;
		}

		// Token: 0x06003D5F RID: 15711 RVA: 0x00626FCC File Offset: 0x006251CC
		public static int Hook_AfterPlacement(int x, int y, int type = 423, int style = 0, int direction = 1, int alternate = 0)
		{
			bool on;
			TELogicSensor.LogicCheckType type2 = TELogicSensor.FigureCheckType(x, y, out on);
			TELogicSensor.GetFrame(x, y, type2, on);
			if (Main.netMode == 1)
			{
				NetMessage.SendTileSquare(Main.myPlayer, x, y, TileChangeType.None);
				NetMessage.SendData(87, -1, -1, null, x, (float)y, (float)TileEntityType<TELogicSensor>.EntityTypeID, 0f, 0, 0, 0);
				return -1;
			}
			return TileEntityType<TELogicSensor>.Place(x, y);
		}

		// Token: 0x06003D60 RID: 15712 RVA: 0x00627028 File Offset: 0x00625228
		public new static void Kill(int x, int y)
		{
			TELogicSensor telogicSensor;
			if (TileEntity.TryGetAt<TELogicSensor>(x, y, out telogicSensor))
			{
				Wiring.blockPlayerTeleportationForOneIteration = (telogicSensor.logicCheck == TELogicSensor.LogicCheckType.PlayerAbove);
				bool flag = false;
				if (telogicSensor.logicCheck == TELogicSensor.LogicCheckType.PlayerAbove && telogicSensor.On)
				{
					flag = true;
				}
				else if (telogicSensor.logicCheck == TELogicSensor.LogicCheckType.Water && telogicSensor.On)
				{
					flag = true;
				}
				else if (telogicSensor.logicCheck == TELogicSensor.LogicCheckType.Lava && telogicSensor.On)
				{
					flag = true;
				}
				else if (telogicSensor.logicCheck == TELogicSensor.LogicCheckType.Honey && telogicSensor.On)
				{
					flag = true;
				}
				else if (telogicSensor.logicCheck == TELogicSensor.LogicCheckType.Liquid && telogicSensor.On)
				{
					flag = true;
				}
				if (flag)
				{
					Wiring.HitSwitch((int)telogicSensor.Position.X, (int)telogicSensor.Position.Y);
					NetMessage.SendData(59, -1, -1, null, (int)telogicSensor.Position.X, (float)telogicSensor.Position.Y, 0f, 0f, 0, 0, 0);
				}
				Wiring.blockPlayerTeleportationForOneIteration = false;
				if (TELogicSensor.inUpdateLoop)
				{
					TELogicSensor.markedIDsForRemoval.Add(telogicSensor.ID);
					return;
				}
				TileEntity.Remove(telogicSensor, false);
			}
		}

		// Token: 0x06003D61 RID: 15713 RVA: 0x0062712B File Offset: 0x0062532B
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			if (!networkSend)
			{
				writer.Write((byte)this.logicCheck);
				writer.Write(this.On);
			}
		}

		// Token: 0x06003D62 RID: 15714 RVA: 0x00627149 File Offset: 0x00625349
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			if (!networkSend)
			{
				this.logicCheck = (TELogicSensor.LogicCheckType)reader.ReadByte();
				this.On = reader.ReadBoolean();
			}
		}

		// Token: 0x06003D63 RID: 15715 RVA: 0x00627168 File Offset: 0x00625368
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				this.Position.X,
				"x  ",
				this.Position.Y,
				"y ",
				this.logicCheck
			});
		}

		// Token: 0x04006B50 RID: 27472
		private static Dictionary<int, Rectangle> playerBox = new Dictionary<int, Rectangle>();

		// Token: 0x04006B51 RID: 27473
		private static List<Tuple<Point16, bool>> tripPoints = new List<Tuple<Point16, bool>>();

		// Token: 0x04006B52 RID: 27474
		private static List<int> markedIDsForRemoval = new List<int>();

		// Token: 0x04006B53 RID: 27475
		private static bool inUpdateLoop;

		// Token: 0x04006B54 RID: 27476
		private static bool playerBoxFilled;

		// Token: 0x04006B55 RID: 27477
		public TELogicSensor.LogicCheckType logicCheck;

		// Token: 0x04006B56 RID: 27478
		public bool On;

		// Token: 0x04006B57 RID: 27479
		public int CountedData;

		// Token: 0x020006EB RID: 1771
		public enum LogicCheckType
		{
			// Token: 0x04006B59 RID: 27481
			None,
			// Token: 0x04006B5A RID: 27482
			Day,
			// Token: 0x04006B5B RID: 27483
			Night,
			// Token: 0x04006B5C RID: 27484
			PlayerAbove,
			// Token: 0x04006B5D RID: 27485
			Water,
			// Token: 0x04006B5E RID: 27486
			Lava,
			// Token: 0x04006B5F RID: 27487
			Honey,
			// Token: 0x04006B60 RID: 27488
			Liquid
		}
	}
}
