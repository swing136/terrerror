using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000EE RID: 238
	internal class ImporterManager
	{
		// Token: 0x0600059C RID: 1436 RVA: 0x0001D260 File Offset: 0x0001C660
		public ImporterManager(Action<Exception> customErrorHandler)
		{
			foreach (Type type in new TypeScanner(typeof(ContentImporter<>), typeof(ContentImporterAttribute), false, customErrorHandler))
			{
				ContentImporterAttribute value = (ContentImporterAttribute)type.GetCustomAttributes(typeof(ContentImporterAttribute), false)[0];
				Type baseType = type.BaseType;
				while (!baseType.IsGenericType || baseType.GetGenericTypeDefinition() != typeof(ContentImporter<>))
				{
					baseType = baseType.BaseType;
				}
				Type[] genericArguments = baseType.GetGenericArguments();
				Type value2 = genericArguments[0];
				string name = type.Name;
				if (this.importerTypes.ContainsKey(name))
				{
					Exception ex = new PipelineException(Resources.DuplicateImporter, new object[]
					{
						name,
						type.AssemblyQualifiedName,
						this.importerTypes[name].AssemblyQualifiedName
					});
					if (customErrorHandler == null)
					{
						throw ex;
					}
					customErrorHandler(ex);
				}
				else
				{
					this.importerTypes.Add(name, type);
					this.importerAttributes.Add(name, value);
					this.importerOutputTypes.Add(name, value2);
				}
			}
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001D3D4 File Offset: 0x0001C7D4
		public void GetAvailableImporters(out Dictionary<string, ContentImporterAttribute> attributes, out Dictionary<string, string> outputTypes)
		{
			attributes = new Dictionary<string, ContentImporterAttribute>();
			outputTypes = new Dictionary<string, string>();
			foreach (string key in this.importerTypes.Keys)
			{
				attributes.Add(key, this.importerAttributes[key]);
				outputTypes.Add(key, this.importerOutputTypes[key].AssemblyQualifiedName);
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001D46C File Offset: 0x0001C86C
		public ContentImporterAttribute GetImporterAttribute(string importerName)
		{
			if (!this.importerAttributes.ContainsKey(importerName))
			{
				throw new PipelineException(Resources.CantFindImporter, new object[]
				{
					importerName
				});
			}
			return this.importerAttributes[importerName];
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001D4AC File Offset: 0x0001C8AC
		public IContentImporter GetInstance(string importerName)
		{
			Type type;
			if (!this.importerTypes.TryGetValue(importerName, out type))
			{
				throw new PipelineException(Resources.CantFindImporter, new object[]
				{
					importerName
				});
			}
			return (IContentImporter)Activator.CreateInstance(type);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001D4EC File Offset: 0x0001C8EC
		public string GuessFromFilename(string filename)
		{
			string text = null;
			string extension = Path.GetExtension(filename);
			foreach (KeyValuePair<string, ContentImporterAttribute> keyValuePair in this.importerAttributes)
			{
				foreach (string value in keyValuePair.Value.FileExtensions)
				{
					if (extension.Equals(value, StringComparison.OrdinalIgnoreCase))
					{
						if (text != null)
						{
							throw new PipelineException(Resources.CantDeduceImporterConflict, new object[]
							{
								filename,
								text,
								keyValuePair.Key
							});
						}
						text = keyValuePair.Key;
						break;
					}
				}
			}
			if (text == null)
			{
				throw new PipelineException(Resources.CantDeduceImporterNoneAvailable, new object[]
				{
					filename
				});
			}
			return text;
		}

		// Token: 0x040002CC RID: 716
		private Dictionary<string, Type> importerTypes = new Dictionary<string, Type>();

		// Token: 0x040002CD RID: 717
		private Dictionary<string, ContentImporterAttribute> importerAttributes = new Dictionary<string, ContentImporterAttribute>();

		// Token: 0x040002CE RID: 718
		private Dictionary<string, Type> importerOutputTypes = new Dictionary<string, Type>();
	}
}
