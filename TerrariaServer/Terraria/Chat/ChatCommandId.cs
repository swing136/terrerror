using System;
using System.IO;
using System.Text;
using ReLogic.Utilities;
using Terraria.Chat.Commands;

namespace Terraria.Chat
{
	// Token: 0x02000B02 RID: 2818
	public struct ChatCommandId
	{
		// Token: 0x060051B9 RID: 20921 RVA: 0x006F908A File Offset: 0x006F728A
		private ChatCommandId(string name)
		{
			this._name = name;
		}

		// Token: 0x060051BA RID: 20922 RVA: 0x006F9094 File Offset: 0x006F7294
		public static ChatCommandId FromType<T>() where T : IChatCommand
		{
			ChatCommandAttribute cacheableAttribute = AttributeUtilities.GetCacheableAttribute<T, ChatCommandAttribute>();
			if (cacheableAttribute != null)
			{
				return new ChatCommandId(cacheableAttribute.Name);
			}
			return new ChatCommandId(null);
		}

		// Token: 0x060051BB RID: 20923 RVA: 0x006F90BC File Offset: 0x006F72BC
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this._name ?? "");
		}

		// Token: 0x060051BC RID: 20924 RVA: 0x006F90D3 File Offset: 0x006F72D3
		public static ChatCommandId Deserialize(BinaryReader reader)
		{
			return new ChatCommandId(reader.ReadString());
		}

		// Token: 0x060051BD RID: 20925 RVA: 0x006F90E0 File Offset: 0x006F72E0
		public int GetMaxSerializedSize()
		{
			return 4 + Encoding.UTF8.GetByteCount(this._name ?? "");
		}

		// Token: 0x040078C8 RID: 30920
		private readonly string _name;
	}
}
