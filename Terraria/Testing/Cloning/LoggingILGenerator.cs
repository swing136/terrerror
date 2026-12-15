using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002E0 RID: 736
	internal sealed class LoggingILGenerator
	{
		// Token: 0x06002493 RID: 9363 RVA: 0x00550D9B File Offset: 0x0054EF9B
		public LoggingILGenerator(ILGenerator il, string header)
		{
			this.il = il;
			this.log = new StringBuilder();
			this.log.AppendLine(header);
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x00550DC4 File Offset: 0x0054EFC4
		public LocalBuilder DeclareLocal(Type type)
		{
			LocalBuilder localBuilder = this.il.DeclareLocal(type);
			this.log.AppendLine(string.Concat(new object[]
			{
				".local [",
				localBuilder.LocalIndex,
				"] ",
				type.FullName
			}));
			return localBuilder;
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x00550E1D File Offset: 0x0054F01D
		public void Emit(OpCode opcode)
		{
			this.log.AppendLine("  " + opcode);
			this.il.Emit(opcode);
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x00550E48 File Offset: 0x0054F048
		public void Emit(OpCode opcode, MethodInfo method)
		{
			this.log.AppendLine(string.Concat(new object[]
			{
				"  ",
				opcode,
				" ",
				(method.DeclaringType != null) ? method.DeclaringType.Name : "dynamic",
				"::",
				method.Name
			}));
			this.il.Emit(opcode, method);
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x00550EC8 File Offset: 0x0054F0C8
		public void Emit(OpCode opcode, FieldInfo field)
		{
			this.log.AppendLine(string.Concat(new object[]
			{
				"  ",
				opcode,
				" ",
				field.FieldType.Name,
				" ",
				field.DeclaringType.Name,
				"::",
				field.Name
			}));
			this.il.Emit(opcode, field);
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x00550F48 File Offset: 0x0054F148
		public void Emit(OpCode opcode, LocalBuilder local)
		{
			this.log.AppendLine(string.Concat(new object[]
			{
				"  ",
				opcode,
				" [",
				local.LocalIndex,
				"]"
			}));
			this.il.Emit(opcode, local);
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x00550FA8 File Offset: 0x0054F1A8
		public void Emit(OpCode opcode, Type type)
		{
			this.log.AppendLine(string.Concat(new object[]
			{
				"  ",
				opcode,
				" ",
				type.FullName
			}));
			this.il.Emit(opcode, type);
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x00550FFB File Offset: 0x0054F1FB
		public Label DefineLabel()
		{
			return this.il.DefineLabel();
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x00551008 File Offset: 0x0054F208
		public void MarkLabel(Label label)
		{
			this.log.AppendLine("label_" + label.GetHashCode() + ":");
			this.il.MarkLabel(label);
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x00551044 File Offset: 0x0054F244
		public void Emit(OpCode opcode, Label label)
		{
			this.log.AppendLine(string.Concat(new object[]
			{
				"  ",
				opcode,
				" label_",
				label.GetHashCode()
			}));
			this.il.Emit(opcode, label);
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x005510A3 File Offset: 0x0054F2A3
		public string GetLog()
		{
			return this.log.ToString();
		}

		// Token: 0x04001E77 RID: 7799
		private readonly ILGenerator il;

		// Token: 0x04001E78 RID: 7800
		public readonly StringBuilder log;
	}
}
