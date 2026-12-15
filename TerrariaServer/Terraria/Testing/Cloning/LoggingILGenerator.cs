using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace Terraria.Testing.Cloning
{
	// Token: 0x0200028D RID: 653
	internal sealed class LoggingILGenerator
	{
		// Token: 0x060020DF RID: 8415 RVA: 0x0052964F File Offset: 0x0052784F
		public LoggingILGenerator(ILGenerator il, string header)
		{
			this.il = il;
			this.log = new StringBuilder();
			this.log.AppendLine(header);
		}

		// Token: 0x060020E0 RID: 8416 RVA: 0x00529678 File Offset: 0x00527878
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

		// Token: 0x060020E1 RID: 8417 RVA: 0x005296D1 File Offset: 0x005278D1
		public void Emit(OpCode opcode)
		{
			this.log.AppendLine("  " + opcode);
			this.il.Emit(opcode);
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x005296FC File Offset: 0x005278FC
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

		// Token: 0x060020E3 RID: 8419 RVA: 0x0052977C File Offset: 0x0052797C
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

		// Token: 0x060020E4 RID: 8420 RVA: 0x005297FC File Offset: 0x005279FC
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

		// Token: 0x060020E5 RID: 8421 RVA: 0x0052985C File Offset: 0x00527A5C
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

		// Token: 0x060020E6 RID: 8422 RVA: 0x005298AF File Offset: 0x00527AAF
		public Label DefineLabel()
		{
			return this.il.DefineLabel();
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x005298BC File Offset: 0x00527ABC
		public void MarkLabel(Label label)
		{
			this.log.AppendLine("label_" + label.GetHashCode() + ":");
			this.il.MarkLabel(label);
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x005298F8 File Offset: 0x00527AF8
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

		// Token: 0x060020E9 RID: 8425 RVA: 0x00529957 File Offset: 0x00527B57
		public string GetLog()
		{
			return this.log.ToString();
		}

		// Token: 0x04001C04 RID: 7172
		private readonly ILGenerator il;

		// Token: 0x04001C05 RID: 7173
		public readonly StringBuilder log;
	}
}
