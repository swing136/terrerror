using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.UI;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF6 RID: 2806
	public abstract class TileEntity
	{
		// Token: 0x06005116 RID: 20758 RVA: 0x006F84C9 File Offset: 0x006F66C9
		public static int AssignNewID()
		{
			return TileEntity.TileEntitiesNextID++;
		}

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06005117 RID: 20759 RVA: 0x006F84D8 File Offset: 0x006F66D8
		// (remove) Token: 0x06005118 RID: 20760 RVA: 0x006F850C File Offset: 0x006F670C
		public static event Action _UpdateStart;

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06005119 RID: 20761 RVA: 0x006F8540 File Offset: 0x006F6740
		// (remove) Token: 0x0600511A RID: 20762 RVA: 0x006F8574 File Offset: 0x006F6774
		public static event Action _UpdateEnd;

		// Token: 0x0600511B RID: 20763 RVA: 0x006F85A7 File Offset: 0x006F67A7
		public static void Clear()
		{
			TileEntity.ByID.Clear();
			TileEntity.ByPosition.Clear();
			TileEntity.UpdateEntities.Clear();
			TileEntity.TileEntitiesNextID = 0;
		}

		// Token: 0x0600511C RID: 20764 RVA: 0x006F85D0 File Offset: 0x006F67D0
		public static void PerformUpdates()
		{
			TileEntity.UpdateStart();
			foreach (TileEntity tileEntity in TileEntity.UpdateEntities)
			{
				tileEntity.Update();
			}
			TileEntity.UpdateEnd();
		}

		// Token: 0x0600511D RID: 20765 RVA: 0x006F862C File Offset: 0x006F682C
		private static void UpdateStart()
		{
			if (TileEntity._UpdateStart != null)
			{
				TileEntity._UpdateStart();
			}
		}

		// Token: 0x0600511E RID: 20766 RVA: 0x006F863F File Offset: 0x006F683F
		private static void UpdateEnd()
		{
			if (TileEntity._UpdateEnd != null)
			{
				TileEntity._UpdateEnd();
			}
		}

		// Token: 0x0600511F RID: 20767 RVA: 0x006F8654 File Offset: 0x006F6854
		public static void Add(TileEntity ent)
		{
			object entityCreationLock = TileEntity.EntityCreationLock;
			lock (entityCreationLock)
			{
				TileEntity.ByID[ent.ID] = ent;
				TileEntity.ByPosition[ent.Position] = ent;
				if (ent.RequiresUpdates)
				{
					TileEntity.UpdateEntities.Add(ent);
				}
			}
		}

		// Token: 0x06005120 RID: 20768 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnPlaced()
		{
		}

		// Token: 0x06005121 RID: 20769 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnRemoved()
		{
		}

		// Token: 0x06005122 RID: 20770 RVA: 0x006F86C4 File Offset: 0x006F68C4
		protected static int Place(int x, int y, int type)
		{
			TileEntity tileEntity = TileEntity.manager.GenerateInstance(type);
			tileEntity.Position = new Point16(x, y);
			tileEntity.ID = TileEntity.AssignNewID();
			tileEntity.type = (byte)type;
			TileEntity.Add(tileEntity);
			tileEntity.OnPlaced();
			return tileEntity.ID;
		}

		// Token: 0x06005123 RID: 20771 RVA: 0x006F8704 File Offset: 0x006F6904
		public static void Kill(int x, int y, int type)
		{
			TileEntity tileEntity;
			if (TileEntity.ByPosition.TryGetValue(new Point16(x, y), out tileEntity) && (int)tileEntity.type == type)
			{
				TileEntity.Remove(tileEntity, false);
			}
		}

		// Token: 0x06005124 RID: 20772 RVA: 0x006F8738 File Offset: 0x006F6938
		public static void Remove(TileEntity entity, bool ignorePosition = false)
		{
			object entityCreationLock = TileEntity.EntityCreationLock;
			lock (entityCreationLock)
			{
				if (entity.RequiresUpdates)
				{
					TileEntity.UpdateEntities.Remove(entity);
				}
				TileEntity.ByID.Remove(entity.ID);
				if (!ignorePosition)
				{
					TileEntity.ByPosition.Remove(entity.Position);
				}
			}
			entity.OnRemoved();
		}

		// Token: 0x06005125 RID: 20773 RVA: 0x006F87B0 File Offset: 0x006F69B0
		public static void InitializeAll()
		{
			TileEntity.manager = new TileEntitiesManager();
			TileEntity.manager.RegisterAll();
		}

		// Token: 0x06005126 RID: 20774 RVA: 0x006F87C6 File Offset: 0x006F69C6
		public static void PlaceEntityNet(int x, int y, int type)
		{
			if (!WorldGen.InWorld(x, y, 0))
			{
				return;
			}
			if (TileEntity.ByPosition.ContainsKey(new Point16(x, y)))
			{
				return;
			}
			TileEntity.manager.NetPlaceEntity(type, x, y);
		}

		// Token: 0x06005127 RID: 20775 RVA: 0x006F87F4 File Offset: 0x006F69F4
		public static bool TryGetAt<T>(int x, int y, out T result) where T : TileEntity
		{
			result = default(T);
			TileEntity tileEntity;
			if (TileEntity.ByPosition.TryGetValue(new Point16(x, y), out tileEntity))
			{
				result = (tileEntity as T);
			}
			return result != null;
		}

		// Token: 0x06005128 RID: 20776 RVA: 0x006F883C File Offset: 0x006F6A3C
		public static bool TryGet<T>(int id, out T result) where T : TileEntity
		{
			result = default(T);
			TileEntity tileEntity;
			if (TileEntity.ByID.TryGetValue(id, out tileEntity))
			{
				result = (tileEntity as T);
			}
			return result != null;
		}

		// Token: 0x06005129 RID: 20777 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void Update()
		{
		}

		// Token: 0x0600512A RID: 20778 RVA: 0x006F887E File Offset: 0x006F6A7E
		public static void Write(BinaryWriter writer, TileEntity ent, bool networkSend = false)
		{
			writer.Write(ent.type);
			ent.WriteInner(writer, networkSend);
		}

		// Token: 0x0600512B RID: 20779 RVA: 0x006F8894 File Offset: 0x006F6A94
		public static TileEntity Read(BinaryReader reader, int gameVersion, bool networkSend = false)
		{
			byte id = reader.ReadByte();
			TileEntity tileEntity = TileEntity.manager.GenerateInstance((int)id);
			tileEntity.type = id;
			tileEntity.ReadInner(reader, gameVersion, networkSend);
			return tileEntity;
		}

		// Token: 0x0600512C RID: 20780 RVA: 0x006F88C3 File Offset: 0x006F6AC3
		private void WriteInner(BinaryWriter writer, bool networkSend)
		{
			if (!networkSend)
			{
				writer.Write(this.ID);
			}
			writer.Write(this.Position.X);
			writer.Write(this.Position.Y);
			this.WriteExtraData(writer, networkSend);
		}

		// Token: 0x0600512D RID: 20781 RVA: 0x006F88FE File Offset: 0x006F6AFE
		private void ReadInner(BinaryReader reader, int gameVersion, bool networkSend)
		{
			if (!networkSend)
			{
				this.ID = reader.ReadInt32();
			}
			this.Position = new Point16(reader.ReadInt16(), reader.ReadInt16());
			this.ReadExtraData(reader, gameVersion, networkSend);
		}

		// Token: 0x0600512E RID: 20782 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
		}

		// Token: 0x0600512F RID: 20783 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
		}

		// Token: 0x06005130 RID: 20784 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnPlayerUpdate(Player player)
		{
		}

		// Token: 0x06005131 RID: 20785 RVA: 0x006F8930 File Offset: 0x006F6B30
		public static bool IsOccupied(int id, out int interactingPlayer)
		{
			interactingPlayer = -1;
			for (int i = 0; i < 255; i++)
			{
				Player player = Main.player[i];
				if (player.active && !player.dead && player.tileEntityAnchor.interactEntityID == id)
				{
					interactingPlayer = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005132 RID: 20786 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnInventoryDraw(Player player, SpriteBatch spriteBatch)
		{
		}

		// Token: 0x06005133 RID: 20787 RVA: 0x006F897C File Offset: 0x006F6B7C
		public virtual ItemSlot.AlternateClickAction? GetShiftClickAction(Item[] inv, int context = 0, int slot = 0)
		{
			return null;
		}

		// Token: 0x06005134 RID: 20788 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public virtual bool PerformShiftClickAction(Item[] inv, int context = 0, int slot = 0)
		{
			return false;
		}

		// Token: 0x06005135 RID: 20789 RVA: 0x006F8994 File Offset: 0x006F6B94
		public static void BasicOpenCloseInteraction(Player player, int x, int y, int id)
		{
			player.CloseSign(false);
			if (Main.netMode != 1)
			{
				Main.stackSplit = 600;
				player.GamepadEnableGrappleCooldown();
				int num;
				if (!TileEntity.IsOccupied(id, out num))
				{
					TileEntity.SetInteractionAnchor(player, x, y, id);
					return;
				}
				if (num == player.whoAmI)
				{
					SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
					player.tileEntityAnchor.Clear();
					return;
				}
			}
			else
			{
				Main.stackSplit = 600;
				player.GamepadEnableGrappleCooldown();
				int num;
				if (TileEntity.IsOccupied(id, out num))
				{
					if (num == player.whoAmI)
					{
						SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
						player.tileEntityAnchor.Clear();
						NetMessage.SendData(122, -1, -1, null, -1, (float)Main.myPlayer, 0f, 0f, 0, 0, 0);
						return;
					}
				}
				else
				{
					NetMessage.SendData(122, -1, -1, null, id, (float)Main.myPlayer, 0f, 0f, 0, 0, 0);
				}
			}
		}

		// Token: 0x06005136 RID: 20790 RVA: 0x006F8A84 File Offset: 0x006F6C84
		public static void SetInteractionAnchor(Player player, int x, int y, int id)
		{
			player.chest = -1;
			player.SetTalkNPC(-1);
			if (player.whoAmI == Main.myPlayer)
			{
				bool flag = player.tileEntityAnchor.interactEntityID == -1;
				IngameUIWindows.CloseAll(true);
				Main.playerInventory = true;
				Main.PipsUseGrid = false;
				if (PlayerInput.GrappleAndInteractAreShared)
				{
					PlayerInput.Triggers.JustPressed.Grapple = false;
				}
				if (!flag)
				{
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				}
				else
				{
					SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				}
			}
			player.tileEntityAnchor.Set(id, x, y);
		}

		// Token: 0x06005137 RID: 20791 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void RegisterTileEntityID(int assignedID)
		{
		}

		// Token: 0x06005138 RID: 20792 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void NetPlaceEntityAttempt(int x, int y)
		{
		}

		// Token: 0x06005139 RID: 20793 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public virtual bool IsTileValidForEntity(int x, int y)
		{
			return false;
		}

		// Token: 0x0600513A RID: 20794 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public virtual TileEntity GenerateInstance()
		{
			return null;
		}

		// Token: 0x0600513B RID: 20795 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnWorldLoaded()
		{
		}

		// Token: 0x04007891 RID: 30865
		public static TileEntitiesManager manager;

		// Token: 0x04007892 RID: 30866
		public const int MaxEntitiesPerChunk = 1000;

		// Token: 0x04007893 RID: 30867
		public static object EntityCreationLock = new object();

		// Token: 0x04007894 RID: 30868
		public static List<TileEntity> UpdateEntities = new List<TileEntity>();

		// Token: 0x04007895 RID: 30869
		public static Dictionary<int, TileEntity> ByID = new Dictionary<int, TileEntity>();

		// Token: 0x04007896 RID: 30870
		public static Dictionary<Point16, TileEntity> ByPosition = new Dictionary<Point16, TileEntity>();

		// Token: 0x04007897 RID: 30871
		public static int TileEntitiesNextID;

		// Token: 0x0400789A RID: 30874
		public int ID;

		// Token: 0x0400789B RID: 30875
		public Point16 Position;

		// Token: 0x0400789C RID: 30876
		public byte type;

		// Token: 0x0400789D RID: 30877
		public bool RequiresUpdates;
	}
}
