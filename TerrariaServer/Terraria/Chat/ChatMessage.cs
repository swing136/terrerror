using System;
using System.IO;
using System.Text;
using Terraria.Chat.Commands;

namespace Terraria.Chat
{
	// Token: 0x02000B07 RID: 2823
	public sealed class ChatMessage
	{
		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060051D6 RID: 20950 RVA: 0x006F96F9 File Offset: 0x006F78F9
		// (set) Token: 0x060051D7 RID: 20951 RVA: 0x006F9701 File Offset: 0x006F7901
		public ChatCommandId CommandId { get; private set; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060051D8 RID: 20952 RVA: 0x006F970A File Offset: 0x006F790A
		// (set) Token: 0x060051D9 RID: 20953 RVA: 0x006F9712 File Offset: 0x006F7912
		public string Text { get; set; }

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060051DA RID: 20954 RVA: 0x006F971B File Offset: 0x006F791B
		// (set) Token: 0x060051DB RID: 20955 RVA: 0x006F9723 File Offset: 0x006F7923
		public bool IsConsumed { get; private set; }

		// Token: 0x060051DC RID: 20956 RVA: 0x006F972C File Offset: 0x006F792C
		public ChatMessage(string message)
		{
			this.CommandId = ChatCommandId.FromType<SayChatCommand>();
			this.Text = message;
			this.IsConsumed = false;
		}

		// Token: 0x060051DD RID: 20957 RVA: 0x006F974D File Offset: 0x006F794D
		private ChatMessage(string message, ChatCommandId commandId)
		{
			this.CommandId = commandId;
			this.Text = message;
		}

		// Token: 0x060051DE RID: 20958 RVA: 0x006F9764 File Offset: 0x006F7964
		public void Serialize(BinaryWriter writer)
		{
			if (this.IsConsumed)
			{
				throw new InvalidOperationException("Message has already been consumed.");
			}
			this.CommandId.Serialize(writer);
			writer.Write(this.Text);
		}

		// Token: 0x060051DF RID: 20959 RVA: 0x006F97A0 File Offset: 0x006F79A0
		public int GetMaxSerializedSize()
		{
			if (this.IsConsumed)
			{
				throw new InvalidOperationException("Message has already been consumed.");
			}
			return 0 + this.CommandId.GetMaxSerializedSize() + (4 + Encoding.UTF8.GetByteCount(this.Text));
		}

		// Token: 0x060051E0 RID: 20960 RVA: 0x006F97E4 File Offset: 0x006F79E4
		public static ChatMessage Deserialize(BinaryReader reader)
		{
			ChatCommandId commandId = ChatCommandId.Deserialize(reader);
			return new ChatMessage(reader.ReadString(), commandId);
		}

		// Token: 0x060051E1 RID: 20961 RVA: 0x006F9804 File Offset: 0x006F7A04
		public void SetCommand(ChatCommandId commandId)
		{
			if (this.IsConsumed)
			{
				throw new InvalidOperationException("Message has already been consumed.");
			}
			this.CommandId = commandId;
		}

		// Token: 0x060051E2 RID: 20962 RVA: 0x006F9820 File Offset: 0x006F7A20
		public void SetCommand<T>() where T : IChatCommand
		{
			if (this.IsConsumed)
			{
				throw new InvalidOperationException("Message has already been consumed.");
			}
			this.CommandId = ChatCommandId.FromType<T>();
		}

		// Token: 0x060051E3 RID: 20963 RVA: 0x006F9840 File Offset: 0x006F7A40
		public void Consume()
		{
			this.IsConsumed = true;
		}
	}
}
