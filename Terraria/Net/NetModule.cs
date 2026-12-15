using System;
using System.IO;

namespace Terraria.Net
{
	// Token: 0x02000381 RID: 897
	public abstract class NetModule
	{
		// Token: 0x060028B0 RID: 10416
		public abstract bool Deserialize(BinaryReader reader, int userId);

		// Token: 0x060028B1 RID: 10417 RVA: 0x0055CF94 File Offset: 0x0055B194
		protected static NetPacket CreatePacket<T>(int maxSize = 65530) where T : NetModule
		{
			ushort id = NetManager.Instance.GetId<T>();
			return new NetPacket(id, maxSize);
		}
	}
}
