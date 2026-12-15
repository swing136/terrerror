using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF5 RID: 2805
	public abstract class TileEntityType<T> : TileEntity where T : TileEntity, new()
	{
		// Token: 0x0600510F RID: 20751 RVA: 0x006F8446 File Offset: 0x006F6646
		public override void RegisterTileEntityID(int assignedID)
		{
			TileEntityType<T>.EntityTypeID = (byte)assignedID;
		}

		// Token: 0x06005110 RID: 20752 RVA: 0x006F844F File Offset: 0x006F664F
		public override TileEntity GenerateInstance()
		{
			return Activator.CreateInstance<T>();
		}

		// Token: 0x06005111 RID: 20753 RVA: 0x006F845C File Offset: 0x006F665C
		public override void NetPlaceEntityAttempt(int x, int y)
		{
			int number = TileEntityType<T>.Place(x, y);
			NetMessage.SendData(86, -1, -1, null, number, (float)x, (float)y, 0f, 0, 0, 0);
		}

		// Token: 0x06005112 RID: 20754 RVA: 0x006F8488 File Offset: 0x006F6688
		public static int Place(int x, int y)
		{
			return TileEntity.Place(x, y, (int)TileEntityType<T>.EntityTypeID);
		}

		// Token: 0x06005113 RID: 20755 RVA: 0x006F8496 File Offset: 0x006F6696
		public static void Kill(int x, int y)
		{
			TileEntity.Kill(x, y, (int)TileEntityType<T>.EntityTypeID);
		}

		// Token: 0x06005114 RID: 20756 RVA: 0x006F84A4 File Offset: 0x006F66A4
		public static int Find(int x, int y)
		{
			T t;
			if (!TileEntity.TryGetAt<T>(x, y, out t))
			{
				return -1;
			}
			return t.ID;
		}

		// Token: 0x04007890 RID: 30864
		protected static byte EntityTypeID;
	}
}
