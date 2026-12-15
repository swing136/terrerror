using System;
using System.IO;

namespace Terraria.GameContent
{
	// Token: 0x02000562 RID: 1378
	public interface IPersistentPerWorldContent
	{
		// Token: 0x06003110 RID: 12560
		void Save(BinaryWriter writer);

		// Token: 0x06003111 RID: 12561
		void Load(BinaryReader reader, int gameVersionSaveWasMadeOn);

		// Token: 0x06003112 RID: 12562
		void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn);

		// Token: 0x06003113 RID: 12563
		void Reset();
	}
}
