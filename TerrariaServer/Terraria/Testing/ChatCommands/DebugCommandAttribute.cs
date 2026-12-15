using System;
using System.Reflection;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x020002B0 RID: 688
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	public sealed class DebugCommandAttribute : Attribute
	{
		// Token: 0x0600219E RID: 8606 RVA: 0x0052B8D0 File Offset: 0x00529AD0
		public DebugCommandAttribute(string name, string description, CommandRequirement requirements)
		{
			this.Name = name;
			this.Description = description;
			this.Requirements = requirements;
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x0052B8ED File Offset: 0x00529AED
		public IDebugCommand ToDebugCommand(MethodInfo method)
		{
			return new DebugCommandAttribute.InternalDebugCommand(this, method);
		}

		// Token: 0x04001C66 RID: 7270
		public readonly string Name;

		// Token: 0x04001C67 RID: 7271
		public readonly string Description;

		// Token: 0x04001C68 RID: 7272
		public readonly CommandRequirement Requirements;

		// Token: 0x04001C69 RID: 7273
		public string HelpText;

		// Token: 0x020002B1 RID: 689
		private class InternalDebugCommand : IDebugCommand
		{
			// Token: 0x170002D2 RID: 722
			// (get) Token: 0x060021A0 RID: 8608 RVA: 0x0052B8F6 File Offset: 0x00529AF6
			// (set) Token: 0x060021A1 RID: 8609 RVA: 0x0052B8FE File Offset: 0x00529AFE
			public string Name { get; private set; }

			// Token: 0x170002D3 RID: 723
			// (get) Token: 0x060021A2 RID: 8610 RVA: 0x0052B907 File Offset: 0x00529B07
			// (set) Token: 0x060021A3 RID: 8611 RVA: 0x0052B90F File Offset: 0x00529B0F
			public string Description { get; private set; }

			// Token: 0x170002D4 RID: 724
			// (get) Token: 0x060021A4 RID: 8612 RVA: 0x0052B918 File Offset: 0x00529B18
			// (set) Token: 0x060021A5 RID: 8613 RVA: 0x0052B920 File Offset: 0x00529B20
			public string HelpText { get; private set; }

			// Token: 0x170002D5 RID: 725
			// (get) Token: 0x060021A6 RID: 8614 RVA: 0x0052B929 File Offset: 0x00529B29
			// (set) Token: 0x060021A7 RID: 8615 RVA: 0x0052B931 File Offset: 0x00529B31
			public CommandRequirement Requirements { get; private set; }

			// Token: 0x060021A8 RID: 8616 RVA: 0x0052B93C File Offset: 0x00529B3C
			public InternalDebugCommand(DebugCommandAttribute attribute, MethodInfo method)
			{
				this.Name = attribute.Name;
				this.Description = attribute.Description;
				this.HelpText = attribute.HelpText;
				this.Requirements = attribute.Requirements;
				this._processMethod = (DebugCommandAttribute.InternalDebugCommand.ProcessMethod)Delegate.CreateDelegate(typeof(DebugCommandAttribute.InternalDebugCommand.ProcessMethod), method);
			}

			// Token: 0x060021A9 RID: 8617 RVA: 0x0052B99A File Offset: 0x00529B9A
			public bool Process(DebugMessage message)
			{
				return this._processMethod(message);
			}

			// Token: 0x04001C6E RID: 7278
			private readonly DebugCommandAttribute.InternalDebugCommand.ProcessMethod _processMethod;

			// Token: 0x020002B2 RID: 690
			// (Invoke) Token: 0x060021AB RID: 8619
			private delegate bool ProcessMethod(DebugMessage message);
		}
	}
}
