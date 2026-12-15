using System;
using System.IO;
using System.Text;
using Terraria.Chat.Commands;

namespace Terraria.Chat
{
	// Token: 0x02000B08 RID: 2824
	public sealed class ChatMessage
	{
		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060051DF RID: 20959 RVA: 0x006FB429 File Offset: 0x006F9629
		// (set) Token: 0x060051E0 RID: 20960 RVA: 0x006FB431 File Offset: 0x006F9631
		public ChatCommandId CommandId { get; private set; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060051E1 RID: 20961 RVA: 0x006FB43A File Offset: 0x006F963A
		// (set) Token: 0x060051E2 RID: 20962 RVA: 0x006FB442 File Offset: 0x006F9642
		public string Text { get; set; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060051E3 RID: 20963 RVA: 0x006FB44B File Offset: 0x006F964B
		// (set) Token: 0x060051E4 RID: 20964 RVA: 0x006FB453 File Offset: 0x006F9653
		public bool IsConsumed { get; private set; }

		// Token: 0x060051E5 RID: 20965 RVA: 0x006FB45C File Offset: 0x006F965C
		public ChatMessage(string message)
		{
			this.CommandId = ChatCommandId.FromType<SayChatCommand>();
			this.Text = message;
			this.IsConsumed = false;
		}

		// Token: 0x060051E6 RID: 20966 RVA: 0x006FB47D File Offset: 0x006F967D
		private ChatMessage(string message, ChatCommandId commandId)
		{
			this.CommandId = commandId;
			this.Text = message;
		}

		// Token: 0x060051E7 RID: 20967 RVA: 0x006FB494 File Offset: 0x006F9694
		public void Serialize(BinaryWriter writer)
		{
			if (this.IsConsumed)
			{
				throw new InvalidOperationException("Message has already been consumed.");
			}
			this.CommandId.Serialize(writer);
			writer.Write(this.Text);
		}

		// Token: 0x060051E8 RID: 20968 RVA: 0x006FB4D0 File Offset: 0x006F96D0
		public int GetMaxSerializedSize()
		{
			if (this.IsConsumed)
			{
				throw new InvalidOperationException("Message has already been consumed.");
			}
			return 0 + this.CommandId.GetMaxSerializedSize() + (4 + Encoding.UTF8.GetByteCount(this.Text));
		}

		// Token: 0x060051E9 RID: 20969 RVA: 0x006FB514 File Offset: 0x006F9714
		public static ChatMessage Deserialize(BinaryReader reader)
		{
			ChatCommandId commandId = ChatCommandId.Deserialize(reader);
			return new ChatMessage(reader.ReadString(), commandId);
		}

		// Token: 0x060051EA RID: 20970 RVA: 0x006FB534 File Offset: 0x006F9734
		public void SetCommand(ChatCommandId commandId)
		{
			if (this.IsConsumed)
			{
				throw new InvalidOperationException("Message has already been consumed.");
			}
			this.CommandId = commandId;
		}

		// Token: 0x060051EB RID: 20971 RVA: 0x006FB550 File Offset: 0x006F9750
		public void SetCommand<T>() where T : IChatCommand
		{
			if (this.IsConsumed)
			{
				throw new InvalidOperationException("Message has already been consumed.");
			}
			this.CommandId = ChatCommandId.FromType<T>();
		}

		// Token: 0x060051EC RID: 20972 RVA: 0x006FB570 File Offset: 0x006F9770
		public void Consume()
		{
			this.IsConsumed = true;
		}
	}
}
