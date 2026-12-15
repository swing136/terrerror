using System;
using System.IO;

namespace Terraria.Net
{
	// Token: 0x0200035F RID: 863
	public abstract class NetModule
	{
		// Token: 0x060026BB RID: 9915
		public abstract bool Deserialize(BinaryReader reader, int userId);

		// Token: 0x060026BC RID: 9916 RVA: 0x00540D74 File Offset: 0x0053EF74
		protected static NetPacket CreatePacket<T>(int maxSize = 65530) where T : NetModule
		{
			ushort id = NetManager.Instance.GetId<T>();
			return new NetPacket(id, maxSize);
		}
	}
}
