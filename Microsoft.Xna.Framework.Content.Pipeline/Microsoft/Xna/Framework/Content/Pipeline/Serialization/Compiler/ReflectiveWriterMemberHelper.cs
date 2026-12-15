using System;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000161 RID: 353
	internal class ReflectiveWriterMemberHelper : MemberHelperBase<ContentCompiler>
	{
		// Token: 0x0600080B RID: 2059 RVA: 0x00028074 File Offset: 0x00027474
		protected override void Initialize(ContentCompiler compiler, FieldInfo fieldInfo, bool canWrite)
		{
			this.valueGetter = ReflectionEmitUtils.GenerateGetter(fieldInfo);
			this.Initialize(compiler, fieldInfo, fieldInfo.FieldType);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0002809C File Offset: 0x0002749C
		protected override void Initialize(ContentCompiler compiler, PropertyInfo propertyInfo)
		{
			this.valueGetter = ReflectionEmitUtils.GenerateGetter(propertyInfo);
			this.Initialize(compiler, propertyInfo, propertyInfo.PropertyType);
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x000280C4 File Offset: 0x000274C4
		private void Initialize(ContentCompiler compiler, MemberInfo memberInfo, Type memberType)
		{
			this.typeWriter = compiler.GetTypeWriter(memberType);
			this.sharedResource = MemberHelperBase<ContentCompiler>.IsSharedResource(memberInfo);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x000280EC File Offset: 0x000274EC
		public void Write(ContentWriter output, object parentInstance)
		{
			object value = this.valueGetter(parentInstance);
			if (this.sharedResource)
			{
				output.WriteSharedResource<object>(value);
				return;
			}
			output.WriteObject<object>(value, this.typeWriter);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00028124 File Offset: 0x00027524
		protected override bool CanDeserializeIntoExistingObject(ContentCompiler compiler, Type memberType)
		{
			return compiler.GetTypeWriter(memberType).CanDeserializeIntoExistingObject;
		}

		// Token: 0x04000392 RID: 914
		private ContentTypeWriter typeWriter;

		// Token: 0x04000393 RID: 915
		private ReflectionEmitUtils.GetterMethod valueGetter;

		// Token: 0x04000394 RID: 916
		private bool sharedResource;
	}
}
