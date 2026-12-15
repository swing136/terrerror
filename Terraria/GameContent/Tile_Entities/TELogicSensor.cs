using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020008A7 RID: 2215
	public class TELogicSensor : TileEntityType<TELogicSensor>
	{
		// Token: 0x06004513 RID: 17683 RVA: 0x00652837 File Offset: 0x00650A37
		public override void RegisterTileEntityID(int assignedID)
		{
			base.RegisterTileEntityID(assignedID);
			TileEntity._UpdateStart += TELogicSensor.UpdateStartInternal;
			TileEntity._UpdateEnd += TELogicSensor.UpdateEndInternal;
		}

		// Token: 0x06004514 RID: 17684 RVA: 0x00652862 File Offset: 0x00650A62
		public override void OnPlaced()
		{
			this.FigureCheckState();
		}

		// Token: 0x06004515 RID: 17685 RVA: 0x0065286A File Offset: 0x00650A6A
		public override bool IsTileValidForEntity(int x, int y)
		{
			return TELogicSensor.ValidTile(x, y);
		}

		// Token: 0x06004516 RID: 17686 RVA: 0x00652873 File Offset: 0x00650A73
		private static void UpdateStartInternal()
		{
			TELogicSensor.inUpdateLoop = true;
			TELogicSensor.markedIDsForRemoval.Clear();
			TELogicSensor.playerBox.Clear();
			TELogicSensor.playerBoxFilled = false;
			TELogicSensor.FillPlayerHitboxes();
		}

		// Token: 0x06004517 RID: 17687 RVA: 0x0065289C File Offset: 0x00650A9C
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

		// Token: 0x06004518 RID: 17688 RVA: 0x006528F8 File Offset: 0x00650AF8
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

		// Token: 0x06004519 RID: 17689 RVA: 0x00652A08 File Offset: 0x00650C08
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

		// Token: 0x0600451A RID: 17690 RVA: 0x00652A88 File Offset: 0x00650C88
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

		// Token: 0x0600451B RID: 17691 RVA: 0x00652B40 File Offset: 0x00650D40
		public static bool ValidTile(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 423 && Main.tile[x, y].frameY % 18 == 0 && Main.tile[x, y].frameX % 18 == 0;
		}

		// Token: 0x0600451C RID: 17692 RVA: 0x00652BA7 File Offset: 0x00650DA7
		public TELogicSensor()
		{
			this.logicCheck = TELogicSensor.LogicCheckType.None;
			this.On = false;
			this.RequiresUpdates = true;
		}

		// Token: 0x0600451D RID: 17693 RVA: 0x00652BC4 File Offset: 0x00650DC4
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

		// Token: 0x0600451E RID: 17694 RVA: 0x00652C48 File Offset: 0x00650E48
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

		// Token: 0x0600451F RID: 17695 RVA: 0x00652DB8 File Offset: 0x00650FB8
		public void FigureCheckState()
		{
			this.logicCheck = TELogicSensor.FigureCheckType((int)this.Position.X, (int)this.Position.Y, out this.On);
			TELogicSensor.GetFrame((int)this.Position.X, (int)this.Position.Y, this.logicCheck, this.On);
		}

		// Token: 0x06004520 RID: 17696 RVA: 0x00652E14 File Offset: 0x00651014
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

		// Token: 0x06004521 RID: 17697 RVA: 0x00652F01 File Offset: 0x00651101
		public static bool SanityCheck(int x, int y)
		{
			if (!Main.tile[x, y].active() || Main.tile[x, y].type != 423)
			{
				TELogicSensor.Kill(x, y);
				return false;
			}
			return true;
		}

		// Token: 0x06004522 RID: 17698 RVA: 0x00652F38 File Offset: 0x00651138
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

		// Token: 0x06004523 RID: 17699 RVA: 0x00652F94 File Offset: 0x00651194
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

		// Token: 0x06004524 RID: 17700 RVA: 0x00653097 File Offset: 0x00651297
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			if (!networkSend)
			{
				writer.Write((byte)this.logicCheck);
				writer.Write(this.On);
			}
		}

		// Token: 0x06004525 RID: 17701 RVA: 0x006530B5 File Offset: 0x006512B5
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			if (!networkSend)
			{
				this.logicCheck = (TELogicSensor.LogicCheckType)reader.ReadByte();
				this.On = reader.ReadBoolean();
			}
		}

		// Token: 0x06004526 RID: 17702 RVA: 0x006530D4 File Offset: 0x006512D4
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

		// Token: 0x04006F99 RID: 28569
		private static Dictionary<int, Rectangle> playerBox = new Dictionary<int, Rectangle>();

		// Token: 0x04006F9A RID: 28570
		private static List<Tuple<Point16, bool>> tripPoints = new List<Tuple<Point16, bool>>();

		// Token: 0x04006F9B RID: 28571
		private static List<int> markedIDsForRemoval = new List<int>();

		// Token: 0x04006F9C RID: 28572
		private static bool inUpdateLoop;

		// Token: 0x04006F9D RID: 28573
		private static bool playerBoxFilled;

		// Token: 0x04006F9E RID: 28574
		public TELogicSensor.LogicCheckType logicCheck;

		// Token: 0x04006F9F RID: 28575
		public bool On;

		// Token: 0x04006FA0 RID: 28576
		public int CountedData;

		// Token: 0x020008A8 RID: 2216
		public enum LogicCheckType
		{
			// Token: 0x04006FA2 RID: 28578
			None,
			// Token: 0x04006FA3 RID: 28579
			Day,
			// Token: 0x04006FA4 RID: 28580
			Night,
			// Token: 0x04006FA5 RID: 28581
			PlayerAbove,
			// Token: 0x04006FA6 RID: 28582
			Water,
			// Token: 0x04006FA7 RID: 28583
			Lava,
			// Token: 0x04006FA8 RID: 28584
			Honey,
			// Token: 0x04006FA9 RID: 28585
			Liquid
		}
	}
}
