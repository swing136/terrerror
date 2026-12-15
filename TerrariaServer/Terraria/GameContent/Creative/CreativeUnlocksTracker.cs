using System;
using System.IO;

namespace Terraria.GameContent.Creative
{
	// Token: 0x02000917 RID: 2327
	public class CreativeUnlocksTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x06004820 RID: 18464 RVA: 0x0069F097 File Offset: 0x0069D297
		public void Save(BinaryWriter writer)
		{
			this.ItemSacrifices.Save(writer);
		}

		// Token: 0x06004821 RID: 18465 RVA: 0x0069F0A5 File Offset: 0x0069D2A5
		public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			this.ItemSacrifices.Load(reader, gameVersionSaveWasMadeOn);
		}

		// Token: 0x06004822 RID: 18466 RVA: 0x0069F0B4 File Offset: 0x0069D2B4
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			this.ValidateWorld(reader, gameVersionSaveWasMadeOn);
		}

		// Token: 0x06004823 RID: 18467 RVA: 0x0069F0BE File Offset: 0x0069D2BE
		public void Reset()
		{
			this.ItemSacrifices.Reset();
		}

		// Token: 0x06004824 RID: 18468 RVA: 0x0069F0CB File Offset: 0x0069D2CB
		public void OnPlayerJoining(int playerIndex)
		{
			this.ItemSacrifices.OnPlayerJoining(playerIndex);
		}

		// Token: 0x0400725A RID: 29274
		public ItemsSacrificedUnlocksTracker ItemSacrifices = new ItemsSacrificedUnlocksTracker();
	}
}
