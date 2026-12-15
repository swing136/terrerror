using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200011E RID: 286
	public abstract class ContentTypeWriter
	{
		// Token: 0x06000720 RID: 1824 RVA: 0x0002503C File Offset: 0x0002443C
		protected ContentTypeWriter(Type targetType)
		{
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			if (targetType.IsByRef || targetType.IsPointer)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.BadTypePointerOrReference, new object[]
				{
					targetType
				}));
			}
			if (targetType.ContainsGenericParameters)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.BadTypeOpenGeneric, new object[]
				{
					targetType
				}));
			}
			this.targetType = targetType;
			this.TargetIsValueType = targetType.IsValueType;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x000250D0 File Offset: 0x000244D0
		internal void DoInitialize(ContentCompiler compiler)
		{
			this.Initialize(compiler);
			if (this.targetType.IsGenericType)
			{
				this.genericArgumentWriters = new List<ContentTypeWriter>();
				foreach (Type type in this.targetType.GetGenericArguments())
				{
					this.genericArgumentWriters.Add(compiler.GetTypeWriter(type));
				}
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0002512C File Offset: 0x0002452C
		protected virtual void Initialize(ContentCompiler compiler)
		{
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x0002513C File Offset: 0x0002453C
		public Type TargetType
		{
			get
			{
				return this.targetType;
			}
		}

		// Token: 0x06000724 RID: 1828
		protected internal abstract void Write(ContentWriter output, object value);

		// Token: 0x06000725 RID: 1829 RVA: 0x00025150 File Offset: 0x00024550
		public virtual string GetRuntimeType(TargetPlatform targetPlatform)
		{
			string text = ContentTypeWriter.GetTypeName(this.targetType);
			if (!string.IsNullOrEmpty(this.targetType.Namespace))
			{
				text = this.targetType.Namespace + '.' + text;
			}
			text += this.GetGenericArgumentRuntimeTypes(targetPlatform);
			return text + ", " + ContentTypeWriter.GetAssemblyFullName(this.targetType.Assembly, targetPlatform);
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x000251C0 File Offset: 0x000245C0
		internal static string GetStrongTypeName(Type type, TargetPlatform targetPlatform)
		{
			string text = ContentTypeWriter.GetTypeName(type);
			if (!string.IsNullOrEmpty(type.Namespace))
			{
				text = type.Namespace + '.' + text;
			}
			return text + ", " + ContentTypeWriter.GetAssemblyFullName(type.Assembly, targetPlatform);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00025210 File Offset: 0x00024610
		internal static string GetAssemblyFullName(Assembly assembly, TargetPlatform targetPlatform)
		{
			AssemblyName assemblyName = assembly.GetName();
			foreach (ContentTypeWriter.NetCFPlatformDescription netCFPlatformDescription in ContentTypeWriter.NetCFDescs)
			{
				if (netCFPlatformDescription.TargetPlatform == targetPlatform)
				{
					assemblyName = (AssemblyName)assemblyName.Clone();
					if (ContentTypeWriter.KeysAreEqual(assemblyName.GetPublicKeyToken(), ContentTypeWriter.WindowsPublicKeyToken))
					{
						assemblyName.SetPublicKeyToken(netCFPlatformDescription.PublicKeyToken);
						break;
					}
					foreach (string value in netCFPlatformDescription.NetCFAssemblies)
					{
						if (assemblyName.Name.Equals(value, StringComparison.InvariantCulture))
						{
							assemblyName.Version = netCFPlatformDescription.NetCFAssemblyVersion;
							assemblyName.SetPublicKeyToken(netCFPlatformDescription.NetCFPublicKeyToken);
							break;
						}
					}
				}
			}
			return assemblyName.FullName;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x000252C8 File Offset: 0x000246C8
		private static bool KeysAreEqual(byte[] a, byte[] b)
		{
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x000252F8 File Offset: 0x000246F8
		private static string GetTypeName(Type type)
		{
			string text = type.Name;
			Type declaringType = type.DeclaringType;
			if (declaringType != null)
			{
				text = ContentTypeWriter.GetTypeName(declaringType) + '+' + text;
			}
			return text;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00025334 File Offset: 0x00024734
		internal string GetGenericArgumentRuntimeTypes(TargetPlatform targetPlatform)
		{
			if (this.genericArgumentWriters == null)
			{
				return string.Empty;
			}
			string text = string.Empty;
			for (int i = 0; i < this.genericArgumentWriters.Count; i++)
			{
				if (i > 0)
				{
					text += ',';
				}
				object obj = text;
				text = string.Concat(new object[]
				{
					obj,
					'[',
					this.genericArgumentWriters[i].GetRuntimeType(targetPlatform),
					']'
				});
			}
			return '[' + text + ']';
		}

		// Token: 0x0600072B RID: 1835
		public abstract string GetRuntimeReader(TargetPlatform targetPlatform);

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x000253D0 File Offset: 0x000247D0
		public virtual int TypeVersion
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x000253E0 File Offset: 0x000247E0
		protected internal virtual bool ShouldCompressContent(TargetPlatform targetPlatform, object value)
		{
			return true;
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x000253F0 File Offset: 0x000247F0
		public virtual bool CanDeserializeIntoExistingObject
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400037A RID: 890
		private Type targetType;

		// Token: 0x0400037B RID: 891
		internal readonly bool TargetIsValueType;

		// Token: 0x0400037C RID: 892
		private List<ContentTypeWriter> genericArgumentWriters;

		// Token: 0x0400037D RID: 893
		private static readonly byte[] WindowsPublicKeyToken = new byte[]
		{
			132,
			44,
			248,
			190,
			29,
			229,
			5,
			83
		};

		// Token: 0x0400037E RID: 894
		private static readonly ContentTypeWriter.NetCFPlatformDescription[] NetCFDescs = new ContentTypeWriter.NetCFPlatformDescription[]
		{
			new ContentTypeWriter.NetCFPlatformDescription(TargetPlatform.Xbox360, new byte[]
			{
				132,
				44,
				248,
				190,
				29,
				229,
				5,
				83
			}, new string[]
			{
				"mscorlib",
				"System",
				"System.Xml"
			}, new byte[]
			{
				28,
				158,
				37,
				150,
				134,
				249,
				33,
				224
			}, new Version(3, 7, 0, 0)),
			new ContentTypeWriter.NetCFPlatformDescription(TargetPlatform.WindowsPhone, new byte[]
			{
				132,
				44,
				248,
				190,
				29,
				229,
				5,
				83
			}, new string[]
			{
				"mscorlib",
				"System",
				"System.Xml"
			}, new byte[]
			{
				150,
				157,
				184,
				5,
				61,
				51,
				34,
				172
			}, new Version(3, 7, 0, 0))
		};

		// Token: 0x0200011F RID: 287
		internal class NetCFPlatformDescription
		{
			// Token: 0x06000730 RID: 1840 RVA: 0x000254D8 File Offset: 0x000248D8
			public NetCFPlatformDescription(TargetPlatform targetPlatform, byte[] publicKeyToken, string[] netCFAssemblies, byte[] netCFPublicKeyToken, Version netCFAssemblyVersion)
			{
				this.TargetPlatform = targetPlatform;
				this.PublicKeyToken = publicKeyToken;
				this.NetCFAssemblies = netCFAssemblies;
				this.NetCFPublicKeyToken = netCFPublicKeyToken;
				this.NetCFAssemblyVersion = netCFAssemblyVersion;
			}

			// Token: 0x0400037F RID: 895
			public TargetPlatform TargetPlatform;

			// Token: 0x04000380 RID: 896
			public byte[] PublicKeyToken;

			// Token: 0x04000381 RID: 897
			public string[] NetCFAssemblies;

			// Token: 0x04000382 RID: 898
			public byte[] NetCFPublicKeyToken;

			// Token: 0x04000383 RID: 899
			public Version NetCFAssemblyVersion;
		}
	}
}
