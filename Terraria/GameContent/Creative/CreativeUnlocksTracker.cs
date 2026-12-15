using System;
using System.IO;

namespace Terraria.GameContent.Creative
{
	// Token: 0x02000709 RID: 1801
	public class CreativeUnlocksTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x06003945 RID: 14661 RVA: 0x005F1057 File Offset: 0x005EF257
		public void Save(BinaryWriter writer)
		{
			this.ItemSacrifices.Save(writer);
		}

		// Token: 0x06003946 RID: 14662 RVA: 0x005F1065 File Offset: 0x005EF265
		public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			this.ItemSacrifices.Load(reader, gameVersionSaveWasMadeOn);
		}

		// Token: 0x06003947 RID: 14663 RVA: 0x005F1074 File Offset: 0x005EF274
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			this.ValidateWorld(reader, gameVersionSaveWasMadeOn);
		}

		// Token: 0x06003948 RID: 14664 RVA: 0x005F107E File Offset: 0x005EF27E
		public void Reset()
		{
			this.ItemSacrifices.Reset();
		}

		// Token: 0x06003949 RID: 14665 RVA: 0x005F108B File Offset: 0x005EF28B
		public void OnPlayerJoining(int playerIndex)
		{
			this.ItemSacrifices.OnPlayerJoining(playerIndex);
		}

		// Token: 0x04006635 RID: 26165
		public ItemsSacrificedUnlocksTracker ItemSacrifices = new ItemsSacrificedUnlocksTracker();
	}
}
