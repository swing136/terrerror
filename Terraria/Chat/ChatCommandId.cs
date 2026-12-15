using System;
using System.IO;
using System.Text;
using ReLogic.Utilities;
using Terraria.Chat.Commands;

namespace Terraria.Chat
{
	// Token: 0x02000B03 RID: 2819
	public struct ChatCommandId
	{
		// Token: 0x060051C2 RID: 20930 RVA: 0x006FADBA File Offset: 0x006F8FBA
		private ChatCommandId(string name)
		{
			this._name = name;
		}

		// Token: 0x060051C3 RID: 20931 RVA: 0x006FADC4 File Offset: 0x006F8FC4
		public static ChatCommandId FromType<T>() where T : IChatCommand
		{
			ChatCommandAttribute cacheableAttribute = AttributeUtilities.GetCacheableAttribute<T, ChatCommandAttribute>();
			if (cacheableAttribute != null)
			{
				return new ChatCommandId(cacheableAttribute.Name);
			}
			return new ChatCommandId(null);
		}

		// Token: 0x060051C4 RID: 20932 RVA: 0x006FADEC File Offset: 0x006F8FEC
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this._name ?? "");
		}

		// Token: 0x060051C5 RID: 20933 RVA: 0x006FAE03 File Offset: 0x006F9003
		public static ChatCommandId Deserialize(BinaryReader reader)
		{
			return new ChatCommandId(reader.ReadString());
		}

		// Token: 0x060051C6 RID: 20934 RVA: 0x006FAE10 File Offset: 0x006F9010
		public int GetMaxSerializedSize()
		{
			return 4 + Encoding.UTF8.GetByteCount(this._name ?? "");
		}

		// Token: 0x040078CF RID: 30927
		private readonly string _name;
	}
}
