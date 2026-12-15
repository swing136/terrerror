using System;
using System.Reflection;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x02000308 RID: 776
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	public sealed class DebugCommandAttribute : Attribute
	{
		// Token: 0x060025A7 RID: 9639 RVA: 0x00554314 File Offset: 0x00552514
		public DebugCommandAttribute(string name, string description, CommandRequirement requirements)
		{
			this.Name = name;
			this.Description = description;
			this.Requirements = requirements;
		}

		// Token: 0x060025A8 RID: 9640 RVA: 0x00554331 File Offset: 0x00552531
		public IDebugCommand ToDebugCommand(MethodInfo method)
		{
			return new DebugCommandAttribute.InternalDebugCommand(this, method);
		}

		// Token: 0x04001EEB RID: 7915
		public readonly string Name;

		// Token: 0x04001EEC RID: 7916
		public readonly string Description;

		// Token: 0x04001EED RID: 7917
		public readonly CommandRequirement Requirements;

		// Token: 0x04001EEE RID: 7918
		public string HelpText;

		// Token: 0x02000309 RID: 777
		private class InternalDebugCommand : IDebugCommand
		{
			// Token: 0x1700035D RID: 861
			// (get) Token: 0x060025A9 RID: 9641 RVA: 0x0055433A File Offset: 0x0055253A
			// (set) Token: 0x060025AA RID: 9642 RVA: 0x00554342 File Offset: 0x00552542
			public string Name { get; private set; }

			// Token: 0x1700035E RID: 862
			// (get) Token: 0x060025AB RID: 9643 RVA: 0x0055434B File Offset: 0x0055254B
			// (set) Token: 0x060025AC RID: 9644 RVA: 0x00554353 File Offset: 0x00552553
			public string Description { get; private set; }

			// Token: 0x1700035F RID: 863
			// (get) Token: 0x060025AD RID: 9645 RVA: 0x0055435C File Offset: 0x0055255C
			// (set) Token: 0x060025AE RID: 9646 RVA: 0x00554364 File Offset: 0x00552564
			public string HelpText { get; private set; }

			// Token: 0x17000360 RID: 864
			// (get) Token: 0x060025AF RID: 9647 RVA: 0x0055436D File Offset: 0x0055256D
			// (set) Token: 0x060025B0 RID: 9648 RVA: 0x00554375 File Offset: 0x00552575
			public CommandRequirement Requirements { get; private set; }

			// Token: 0x060025B1 RID: 9649 RVA: 0x00554380 File Offset: 0x00552580
			public InternalDebugCommand(DebugCommandAttribute attribute, MethodInfo method)
			{
				this.Name = attribute.Name;
				this.Description = attribute.Description;
				this.HelpText = attribute.HelpText;
				this.Requirements = attribute.Requirements;
				this._processMethod = (DebugCommandAttribute.InternalDebugCommand.ProcessMethod)Delegate.CreateDelegate(typeof(DebugCommandAttribute.InternalDebugCommand.ProcessMethod), method);
			}

			// Token: 0x060025B2 RID: 9650 RVA: 0x005543DE File Offset: 0x005525DE
			public bool Process(DebugMessage message)
			{
				return this._processMethod(message);
			}

			// Token: 0x04001EF3 RID: 7923
			private readonly DebugCommandAttribute.InternalDebugCommand.ProcessMethod _processMethod;

			// Token: 0x0200030A RID: 778
			// (Invoke) Token: 0x060025B4 RID: 9652
			private delegate bool ProcessMethod(DebugMessage message);
		}
	}
}
