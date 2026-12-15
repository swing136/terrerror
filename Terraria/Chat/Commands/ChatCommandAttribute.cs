using System;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B0A RID: 2826
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, Inherited = false)]
	public sealed class ChatCommandAttribute : Attribute
	{
		// Token: 0x060051EF RID: 20975 RVA: 0x006FB579 File Offset: 0x006F9779
		public ChatCommandAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x040078E0 RID: 30944
		public readonly string Name;
	}
}
