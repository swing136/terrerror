using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200015F RID: 351
	internal class ReflectiveWriter : ContentTypeWriter
	{
		// Token: 0x060007F9 RID: 2041 RVA: 0x00027BC4 File Offset: 0x00026FC4
		public ReflectiveWriter(Type targetType) : base(targetType)
		{
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00027BE4 File Offset: 0x00026FE4
		protected override void Initialize(ContentCompiler compiler)
		{
			Type baseType = base.TargetType.BaseType;
			if (baseType != null && baseType != typeof(object) && baseType != typeof(ValueType))
			{
				this.baseWriter = compiler.GetTypeWriter(baseType);
			}
			MemberHelperBase<ContentCompiler>.CreateMemberHelpers<ReflectiveWriterMemberHelper>(compiler, base.TargetType, this.memberHelpers);
			object[] customAttributes = base.TargetType.GetCustomAttributes(typeof(ContentSerializerRuntimeTypeAttribute), false);
			if (customAttributes.Length == 1)
			{
				this.runtimeType = ((ContentSerializerRuntimeTypeAttribute)customAttributes[0]).RuntimeType;
			}
			customAttributes = base.TargetType.GetCustomAttributes(typeof(ContentSerializerTypeVersionAttribute), false);
			if (customAttributes.Length == 1)
			{
				this.typeVersion = ((ContentSerializerTypeVersionAttribute)customAttributes[0]).TypeVersion;
			}
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00027CAC File Offset: 0x000270AC
		protected internal override void Write(ContentWriter output, object value)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!base.TargetType.IsAssignableFrom(value.GetType()))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WrongArgumentType, new object[]
				{
					base.TargetType,
					value.GetType()
				}));
			}
			if (this.baseWriter != null)
			{
				this.baseWriter.Write(output, value);
			}
			foreach (ReflectiveWriterMemberHelper reflectiveWriterMemberHelper in this.memberHelpers)
			{
				reflectiveWriterMemberHelper.Write(output, value);
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x00027D80 File Offset: 0x00027180
		public override bool CanDeserializeIntoExistingObject
		{
			get
			{
				return base.TargetType.IsClass;
			}
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00027D98 File Offset: 0x00027198
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			if (this.runtimeType != null)
			{
				return this.runtimeType;
			}
			return base.GetRuntimeType(targetPlatform);
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00027DBC File Offset: 0x000271BC
		public override string GetRuntimeReader(TargetPlatform targetPlatform)
		{
			return "Microsoft.Xna.Framework.Content.ReflectiveReader`1[[" + this.GetRuntimeType(targetPlatform) + "]]";
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x00027DE0 File Offset: 0x000271E0
		public override int TypeVersion
		{
			get
			{
				return this.typeVersion;
			}
		}

		// Token: 0x0400038E RID: 910
		private ContentTypeWriter baseWriter;

		// Token: 0x0400038F RID: 911
		private List<ReflectiveWriterMemberHelper> memberHelpers = new List<ReflectiveWriterMemberHelper>();

		// Token: 0x04000390 RID: 912
		private string runtimeType;

		// Token: 0x04000391 RID: 913
		private int typeVersion;
	}
}
