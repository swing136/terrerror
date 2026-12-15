using System;
using System.IO;

namespace Terraria.GameContent
{
	// Token: 0x02000507 RID: 1287
	public interface IPersistentPerPlayerContent
	{
		// Token: 0x06002F69 RID: 12137
		void Save(Player player, BinaryWriter writer);

		// Token: 0x06002F6A RID: 12138
		void Load(Player player, BinaryReader reader, int gameVersionSaveWasMadeOn);

		// Token: 0x06002F6B RID: 12139
		void ApplyLoadedDataToOutOfPlayerFields(Player player);

		// Token: 0x06002F6C RID: 12140
		void ResetDataForNewPlayer(Player player);

		// Token: 0x06002F6D RID: 12141
		void Reset();
	}
}
