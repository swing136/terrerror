using System;
using System.IO;

namespace Terraria.GameContent
{
	// Token: 0x02000506 RID: 1286
	public interface IPersistentPerWorldContent
	{
		// Token: 0x06002F65 RID: 12133
		void Save(BinaryWriter writer);

		// Token: 0x06002F66 RID: 12134
		void Load(BinaryReader reader, int gameVersionSaveWasMadeOn);

		// Token: 0x06002F67 RID: 12135
		void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn);

		// Token: 0x06002F68 RID: 12136
		void Reset();
	}
}
