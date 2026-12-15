using System;
using System.IO;

namespace Terraria.GameContent
{
	// Token: 0x02000563 RID: 1379
	public interface IPersistentPerPlayerContent
	{
		// Token: 0x06003114 RID: 12564
		void Save(Player player, BinaryWriter writer);

		// Token: 0x06003115 RID: 12565
		void Load(Player player, BinaryReader reader, int gameVersionSaveWasMadeOn);

		// Token: 0x06003116 RID: 12566
		void ApplyLoadedDataToOutOfPlayerFields(Player player);

		// Token: 0x06003117 RID: 12567
		void ResetDataForNewPlayer(Player player);

		// Token: 0x06003118 RID: 12568
		void Reset();
	}
}
