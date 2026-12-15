using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x0200011B RID: 283
	internal class ProcessorManager
	{
		// Token: 0x060006EF RID: 1775 RVA: 0x000239F8 File Offset: 0x00022DF8
		public ProcessorManager(Action<Exception> customErrorHandler, bool filterNonBrowsable)
		{
			foreach (Type type in new TypeScanner(typeof(ContentProcessor<, >), typeof(ContentProcessorAttribute), false, customErrorHandler))
			{
				ContentProcessorAttribute value = (ContentProcessorAttribute)type.GetCustomAttributes(typeof(ContentProcessorAttribute), false)[0];
				if (!filterNonBrowsable || ProcessorManager.IsDesignTimeVisible(type))
				{
					Type baseType = type.BaseType;
					while (!baseType.IsGenericType || baseType.GetGenericTypeDefinition() != typeof(ContentProcessor<, >))
					{
						baseType = baseType.BaseType;
					}
					Type[] genericArguments = baseType.GetGenericArguments();
					Type value2 = genericArguments[0];
					Type value3 = genericArguments[1];
					string name = type.Name;
					if (this.processorTypes.ContainsKey(name))
					{
						Exception ex = new PipelineException(Resources.DuplicateProcessor, new object[]
						{
							name,
							type.AssemblyQualifiedName,
							this.processorTypes[name].AssemblyQualifiedName
						});
						if (customErrorHandler == null)
						{
							throw ex;
						}
						customErrorHandler(ex);
					}
					else
					{
						ProcessorParameterCollection parameters = ProcessorManager.GetParameters(type);
						this.processorTypes.Add(name, type);
						this.processorAttributes.Add(name, value);
						this.processorInputTypes.Add(name, value2);
						this.processorOutputTypes.Add(name, value3);
						this.processorParameters.Add(name, parameters);
					}
				}
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00023BBC File Offset: 0x00022FBC
		public void GetAvailableProcessors(out Dictionary<string, ContentProcessorAttribute> attributes, out Dictionary<string, string> inputTypes, out Dictionary<string, string> outputTypes, out Dictionary<string, ProcessorParameterCollection> parameters)
		{
			attributes = new Dictionary<string, ContentProcessorAttribute>();
			inputTypes = new Dictionary<string, string>();
			outputTypes = new Dictionary<string, string>();
			parameters = new Dictionary<string, ProcessorParameterCollection>();
			foreach (string key in this.processorTypes.Keys)
			{
				attributes.Add(key, this.processorAttributes[key]);
				inputTypes.Add(key, this.processorInputTypes[key].AssemblyQualifiedName);
				outputTypes.Add(key, this.processorOutputTypes[key].AssemblyQualifiedName);
				parameters.Add(key, this.processorParameters[key]);
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00023C94 File Offset: 0x00023094
		public IContentProcessor GetInstance(string processorName, OpaqueDataDictionary parameters, ContentIdentity contentIdentity, ContentBuildLogger buildLogger)
		{
			Type type;
			if (!this.processorTypes.TryGetValue(processorName, out type))
			{
				throw new PipelineException(Resources.CantFindProcessor, new object[]
				{
					processorName
				});
			}
			IContentProcessor contentProcessor = (IContentProcessor)Activator.CreateInstance(type);
			if (parameters != null)
			{
				ProcessorManager.SetProcessorParameters(contentProcessor, parameters, contentIdentity, buildLogger);
			}
			return contentProcessor;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00023CE4 File Offset: 0x000230E4
		public void ValidateProcessorTypes(string processorName, Type inputType, Type outputType)
		{
			Type type;
			Type type2;
			if (!this.processorInputTypes.TryGetValue(processorName, out type) || !this.processorOutputTypes.TryGetValue(processorName, out type2))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.CantFindProcessor, new object[]
				{
					processorName
				}));
			}
			if (!type.IsAssignableFrom(inputType))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.WrongContentProcessorInputType, new object[]
				{
					processorName,
					type,
					inputType
				}));
			}
			if (!outputType.IsAssignableFrom(type2))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.WrongContentProcessorOutputType, new object[]
				{
					processorName,
					type2,
					outputType
				}));
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00023D98 File Offset: 0x00023198
		private static ProcessorParameterCollection GetParameters(Type processorType)
		{
			List<ProcessorParameter> list = new List<ProcessorParameter>();
			PropertyInfo[] properties = processorType.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (!(propertyInfo.GetSetMethod(false) == null) && propertyInfo.GetIndexParameters().Length == 0 && ProcessorManager.IsAllowedProcessorParameterType(propertyInfo.PropertyType) && ProcessorManager.IsBrowsable(propertyInfo))
				{
					list.Add(new ProcessorParameter(propertyInfo.Name, propertyInfo.PropertyType)
					{
						DefaultValue = ProcessorManager.GetDefaultValue(propertyInfo),
						Description = ProcessorManager.GetDescription(propertyInfo),
						DisplayName = ProcessorManager.GetDisplayName(propertyInfo)
					});
				}
			}
			return new ProcessorParameterCollection(list);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00023E44 File Offset: 0x00023244
		private static string GetDisplayName(PropertyInfo property)
		{
			DisplayNameAttribute attribute = ProcessorManager.GetAttribute<DisplayNameAttribute>(property);
			if (attribute != null)
			{
				return attribute.DisplayName;
			}
			return null;
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00023E64 File Offset: 0x00023264
		private static string GetDescription(PropertyInfo property)
		{
			DescriptionAttribute attribute = ProcessorManager.GetAttribute<DescriptionAttribute>(property);
			if (attribute != null)
			{
				return attribute.Description;
			}
			return null;
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00023E84 File Offset: 0x00023284
		private static object GetDefaultValue(PropertyInfo property)
		{
			DefaultValueAttribute attribute = ProcessorManager.GetAttribute<DefaultValueAttribute>(property);
			object obj = null;
			if (attribute != null)
			{
				obj = attribute.Value;
				if (obj != null)
				{
					if (!ProcessorManager.IsAllowedProcessorParameterType(obj.GetType()))
					{
						obj = null;
					}
					else if (obj.GetType().IsEnum)
					{
						obj = Enum.GetName(obj.GetType(), obj);
					}
				}
			}
			return obj;
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00023ED4 File Offset: 0x000232D4
		private static T GetAttribute<T>(PropertyInfo property) where T : class
		{
			if (!property.IsDefined(typeof(T), true))
			{
				return default(T);
			}
			object[] customAttributes = property.GetCustomAttributes(typeof(T), true);
			if (customAttributes.Length != 1)
			{
				throw new InvalidOperationException();
			}
			T t = customAttributes[0] as T;
			if (t == null)
			{
				throw new InvalidOperationException();
			}
			return t;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00023F3C File Offset: 0x0002333C
		private static bool IsBrowsable(PropertyInfo property)
		{
			BrowsableAttribute attribute = ProcessorManager.GetAttribute<BrowsableAttribute>(property);
			return attribute == null || attribute.Browsable;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00023F5C File Offset: 0x0002335C
		private static bool IsDesignTimeVisible(Type type)
		{
			object[] customAttributes = type.GetCustomAttributes(typeof(DesignTimeVisibleAttribute), false);
			if (customAttributes == null || customAttributes.Length == 0)
			{
				return true;
			}
			DesignTimeVisibleAttribute designTimeVisibleAttribute = customAttributes[0] as DesignTimeVisibleAttribute;
			return designTimeVisibleAttribute == null || designTimeVisibleAttribute.Visible;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00023F9C File Offset: 0x0002339C
		private static bool IsAllowedProcessorParameterType(Type type)
		{
			return Array.IndexOf<Type>(ProcessorManager.AllowedParameterTypes, type) >= 0 || type.IsEnum;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00023FC0 File Offset: 0x000233C0
		[SuppressMessage("Microsoft.Design", "CA1031")]
		private static void SetProcessorParameters(object processor, OpaqueDataDictionary parameters, ContentIdentity contentIdentity, ContentBuildLogger buildLogger)
		{
			foreach (KeyValuePair<string, object> keyValuePair in parameters)
			{
				PropertyInfo propertyInfo;
				TypeConverter typeConverter;
				bool flag = ProcessorManager.CanSetParameter(processor, keyValuePair, out propertyInfo, out typeConverter);
				bool flag2 = false;
				if (!flag && keyValuePair.Value != null && keyValuePair.Value is string)
				{
					flag2 = string.IsNullOrEmpty((string)keyValuePair.Value);
				}
				if (!flag)
				{
					if (!flag2)
					{
						string message = string.Format(CultureInfo.CurrentCulture, Resources.ProcessorParametersDictionaryContainsWeirdEntry, new object[]
						{
							keyValuePair
						});
						buildLogger.LogWarning(null, contentIdentity, message, new object[0]);
					}
				}
				else
				{
					try
					{
						object value;
						if (typeConverter != null)
						{
							value = typeConverter.ConvertFrom(null, CultureInfo.InvariantCulture, keyValuePair.Value);
						}
						else
						{
							value = keyValuePair.Value;
						}
						propertyInfo.SetValue(processor, value, null);
					}
					catch (Exception ex)
					{
						if (!flag2)
						{
							string text = (ex.Message == null) ? ex.ToString() : ex.Message;
							buildLogger.LogWarning(null, contentIdentity, Resources.CantSetValueOnProcessor, new object[]
							{
								processor.GetType().Name,
								propertyInfo.Name,
								keyValuePair.Value,
								text
							});
						}
					}
				}
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00024140 File Offset: 0x00023540
		private static bool CanSetParameter(object processor, KeyValuePair<string, object> kvp, out PropertyInfo pinfo, out TypeConverter typeConverter)
		{
			pinfo = null;
			typeConverter = null;
			if (kvp.Key == null || kvp.Value == null)
			{
				return false;
			}
			pinfo = processor.GetType().GetProperty(kvp.Key, BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			if (pinfo == null || pinfo.GetSetMethod(false) == null)
			{
				return false;
			}
			if (!pinfo.PropertyType.IsAssignableFrom(kvp.Value.GetType()))
			{
				typeConverter = TypeDescriptor.GetConverter(pinfo.PropertyType);
				if (typeConverter == null || !typeConverter.CanConvertFrom(kvp.Value.GetType()))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0400035B RID: 859
		private Dictionary<string, Type> processorTypes = new Dictionary<string, Type>();

		// Token: 0x0400035C RID: 860
		private Dictionary<string, ContentProcessorAttribute> processorAttributes = new Dictionary<string, ContentProcessorAttribute>();

		// Token: 0x0400035D RID: 861
		private Dictionary<string, Type> processorInputTypes = new Dictionary<string, Type>();

		// Token: 0x0400035E RID: 862
		private Dictionary<string, Type> processorOutputTypes = new Dictionary<string, Type>();

		// Token: 0x0400035F RID: 863
		private Dictionary<string, ProcessorParameterCollection> processorParameters = new Dictionary<string, ProcessorParameterCollection>();

		// Token: 0x04000360 RID: 864
		private static readonly Type[] AllowedParameterTypes = new Type[]
		{
			typeof(bool),
			typeof(byte),
			typeof(sbyte),
			typeof(char),
			typeof(decimal),
			typeof(double),
			typeof(float),
			typeof(int),
			typeof(uint),
			typeof(long),
			typeof(ulong),
			typeof(short),
			typeof(ushort),
			typeof(string),
			typeof(Vector2),
			typeof(Vector3),
			typeof(Vector4),
			typeof(Color)
		};
	}
}
