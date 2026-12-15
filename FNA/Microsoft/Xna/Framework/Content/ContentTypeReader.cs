using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000144 RID: 324
	public abstract class ContentTypeReader
	{
		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060017B4 RID: 6068 RVA: 0x0003B83A File Offset: 0x00039A3A
		public virtual bool CanDeserializeIntoExistingObject
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x0003B83D File Offset: 0x00039A3D
		public Type TargetType
		{
			get
			{
				return this.targetType;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060017B6 RID: 6070 RVA: 0x0003B845 File Offset: 0x00039A45
		public virtual int TypeVersion
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x0003B848 File Offset: 0x00039A48
		protected ContentTypeReader(Type targetType)
		{
			this.targetType = targetType;
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x0003B857 File Offset: 0x00039A57
		protected internal virtual void Initialize(ContentTypeReaderManager manager)
		{
		}

		// Token: 0x060017B9 RID: 6073
		protected internal abstract object Read(ContentReader input, object existingInstance);

		// Token: 0x04000ACC RID: 2764
		private Type targetType;
	}
}
