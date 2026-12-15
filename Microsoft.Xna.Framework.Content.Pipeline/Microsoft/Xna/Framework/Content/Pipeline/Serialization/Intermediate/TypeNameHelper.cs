using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000164 RID: 356
	internal class TypeNameHelper
	{
		// Token: 0x06000833 RID: 2099 RVA: 0x00028688 File Offset: 0x00027A88
		public void WriteTypeName(XmlWriter output, Type type)
		{
			if (type.IsByRef || type.IsPointer)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.BadTypePointerOrReference, new object[]
				{
					type
				}));
			}
			if (type.ContainsGenericParameters)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.BadTypeOpenGeneric, new object[]
				{
					type
				}));
			}
			string text;
			if (this.typeToXmlName.TryGetValue(type, out text))
			{
				output.WriteString(text);
				return;
			}
			if (!type.IsArray)
			{
				this.WriteClrType(output, type);
				return;
			}
			if (type.GetArrayRank() != 1)
			{
				throw new RankException(Resources.CantSerializeMultidimensionalArrays);
			}
			this.WriteTypeName(output, type.GetElementType());
			output.WriteString("[]");
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00028744 File Offset: 0x00027B44
		private void WriteClrType(XmlWriter output, Type type)
		{
			string text = type.Name;
			int num = text.IndexOf("`");
			if (num >= 0)
			{
				text = text.Substring(0, num);
			}
			Type declaringType = TypeNameHelper.GetDeclaringType(type);
			if (declaringType != null)
			{
				this.WriteClrType(output, declaringType);
				output.WriteString("+" + text);
			}
			else
			{
				TypeNameHelper.WriteTypeAndNamespace(output, text, type.Namespace);
			}
			this.WriteGenericArguments(output, type, declaringType);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x000287B4 File Offset: 0x00027BB4
		private static void WriteTypeAndNamespace(XmlWriter output, string typeName, string clrNamespace)
		{
			if (string.IsNullOrEmpty(clrNamespace))
			{
				output.WriteString(typeName);
				return;
			}
			string text = output.LookupPrefix(clrNamespace);
			if (text != null)
			{
				output.WriteString(text + ':' + typeName);
				return;
			}
			int num = clrNamespace.LastIndexOf('.');
			typeName = clrNamespace.Substring(num + 1) + '.' + typeName;
			if (num > 0)
			{
				clrNamespace = clrNamespace.Substring(0, num);
				TypeNameHelper.WriteTypeAndNamespace(output, typeName, clrNamespace);
				return;
			}
			output.WriteString(typeName);
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00028830 File Offset: 0x00027C30
		private void WriteGenericArguments(XmlWriter output, Type type, Type declaringType)
		{
			if (!type.IsGenericType)
			{
				return;
			}
			Type[] genericArguments = type.GetGenericArguments();
			int i = 0;
			if (declaringType != null && declaringType.IsGenericType)
			{
				i += declaringType.GetGenericArguments().Length;
			}
			if (i >= genericArguments.Length)
			{
				return;
			}
			output.WriteString("[");
			this.WriteTypeName(output, genericArguments[i++]);
			while (i < genericArguments.Length)
			{
				output.WriteString(",");
				this.WriteTypeName(output, genericArguments[i++]);
			}
			output.WriteString("]");
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x000288B8 File Offset: 0x00027CB8
		private static Type GetDeclaringType(Type type)
		{
			Type declaringType = type.DeclaringType;
			if (declaringType == null)
			{
				return null;
			}
			if (!declaringType.IsGenericTypeDefinition)
			{
				return declaringType;
			}
			int num = declaringType.GetGenericArguments().Length;
			Type[] array = new Type[num];
			Array.Copy(type.GetGenericArguments(), array, num);
			return declaringType.MakeGenericType(array);
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00028908 File Offset: 0x00027D08
		public Type ParseTypeName(XmlReader input, string typeName)
		{
			typeName = this.ExpandXmlNamespaces(input, typeName);
			Type type;
			if (this.xmlNameToType.TryGetValue(typeName, out type))
			{
				return type;
			}
			if (typeName.EndsWith("[]"))
			{
				string typeName2 = typeName.Substring(0, typeName.Length - "[]".Length);
				Type type2 = this.ParseTypeName(input, typeName2);
				type = type2.MakeArrayType();
			}
			else
			{
				List<Type> list = new List<Type>();
				string clrTypeName = this.GetClrTypeName(input, typeName, list);
				type = TypeNameHelper.FindType(clrTypeName);
				if (list.Count > 0)
				{
					type = type.MakeGenericType(list.ToArray());
				}
			}
			this.xmlNameToType[typeName] = type;
			return type;
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x000289A8 File Offset: 0x00027DA8
		private string GetClrTypeName(XmlReader input, string typeName, List<Type> genericArguments)
		{
			int num = TypeNameHelper.IndexOfTypeSeparator(typeName);
			if (num > 0)
			{
				string text = typeName.Substring(0, num);
				string text2 = typeName.Substring(num + "+".Length);
				text = this.GetClrTypeName(input, text, genericArguments);
				text2 = this.GetClrTypeName(input, text2, genericArguments);
				typeName = text + "+" + text2;
			}
			else if (typeName.EndsWith("]"))
			{
				typeName = this.ParseGenericArguments(input, typeName, genericArguments);
			}
			return typeName;
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00028A1C File Offset: 0x00027E1C
		private static int IndexOfTypeSeparator(string input)
		{
			int num = 0;
			for (int i = 0; i < input.Length; i++)
			{
				if (TypeNameHelper.SubstringMatches(input, i, "["))
				{
					num++;
				}
				else if (TypeNameHelper.SubstringMatches(input, i, "]"))
				{
					num--;
				}
				else if (TypeNameHelper.SubstringMatches(input, i, "+") && num == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00028A78 File Offset: 0x00027E78
		private string ParseGenericArguments(XmlReader input, string typeName, List<Type> genericArguments)
		{
			int num = typeName.IndexOf("[");
			if (num <= 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.BadTypeNameString, new object[]
				{
					typeName
				}));
			}
			int num2 = num + "[".Length;
			int length = typeName.Length - num2 - "]".Length;
			string input2 = typeName.Substring(num2, length);
			List<string> list = TypeNameHelper.SplitGenericArguments(input2);
			foreach (string typeName2 in list)
			{
				genericArguments.Add(this.ParseTypeName(input, typeName2));
			}
			typeName = typeName.Substring(0, num);
			typeName = typeName + "`" + list.Count.ToString(CultureInfo.InvariantCulture);
			return typeName;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00028B70 File Offset: 0x00027F70
		private static List<string> SplitGenericArguments(string input)
		{
			List<string> list = new List<string>();
			int num = 0;
			int i = 0;
			while (i < input.Length)
			{
				if (TypeNameHelper.SubstringMatches(input, i, ",") && num == 0)
				{
					list.Add(input.Substring(0, i));
					input = input.Substring(i + ",".Length);
					i = 0;
				}
				else
				{
					if (TypeNameHelper.SubstringMatches(input, i, "["))
					{
						num++;
					}
					else if (TypeNameHelper.SubstringMatches(input, i, "]"))
					{
						num--;
					}
					i++;
				}
			}
			if (!string.IsNullOrEmpty(input))
			{
				list.Add(input);
			}
			return list;
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00028C04 File Offset: 0x00028004
		private static bool SubstringMatches(string input, int pos, string token)
		{
			if (token.Length == 1)
			{
				return input[pos] == token[0];
			}
			throw new NotSupportedException();
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00028C30 File Offset: 0x00028030
		private string ExpandXmlNamespaces(XmlReader input, string typeName)
		{
			int startIndex = 0;
			int num;
			while ((num = typeName.IndexOf(':', startIndex)) > 0)
			{
				int num2 = typeName.LastIndexOfAny(this.XmlNamespaceBeginnings, num) + 1;
				string text = typeName.Substring(0, num2);
				string text2 = typeName.Substring(num2, num - num2);
				string text3 = typeName.Substring(num + 1);
				text2 = input.LookupNamespace(text2);
				typeName = string.Concat(new object[]
				{
					text,
					text2,
					'.',
					text3
				});
				startIndex = typeName.Length - text3.Length;
			}
			return typeName;
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00028CC4 File Offset: 0x000280C4
		private static Type FindType(string typeName)
		{
			Type type = Type.GetType(typeName);
			if (type != null)
			{
				return type;
			}
			foreach (Assembly assembly in new AssemblyScanner(true))
			{
				type = assembly.GetType(typeName);
				if (type != null)
				{
					return type;
				}
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.CantFindType, new object[]
			{
				typeName
			}));
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00028D64 File Offset: 0x00028164
		public void AddXmlTypeName(ContentTypeSerializer serializer)
		{
			Type targetType = serializer.TargetType;
			string xmlTypeName = serializer.XmlTypeName;
			if (this.xmlNameToType.ContainsKey(xmlTypeName))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.DuplicateXmlTypeName, new object[]
				{
					serializer.GetType().AssemblyQualifiedName,
					this.xmlNameToType[xmlTypeName].AssemblyQualifiedName,
					xmlTypeName
				}));
			}
			this.typeToXmlName.Add(targetType, xmlTypeName);
			this.xmlNameToType.Add(xmlTypeName, targetType);
		}

		// Token: 0x0400039A RID: 922
		private const string ArraySuffix = "[]";

		// Token: 0x0400039B RID: 923
		private const string NestedTypeSeparator = "+";

		// Token: 0x0400039C RID: 924
		private const string GenericArgumentStart = "[";

		// Token: 0x0400039D RID: 925
		private const string GenericArgumentSeparator = ",";

		// Token: 0x0400039E RID: 926
		private const string GenericArgumentClose = "]";

		// Token: 0x0400039F RID: 927
		private const string ClrGenericMarker = "`";

		// Token: 0x040003A0 RID: 928
		private const char ClrNamespaceSeparator = '.';

		// Token: 0x040003A1 RID: 929
		private const char XmlNamespaceSeparator = ':';

		// Token: 0x040003A2 RID: 930
		private readonly char[] XmlNamespaceBeginnings = new char[]
		{
			'[',
			','
		};

		// Token: 0x040003A3 RID: 931
		private Dictionary<Type, string> typeToXmlName = new Dictionary<Type, string>();

		// Token: 0x040003A4 RID: 932
		private Dictionary<string, Type> xmlNameToType = new Dictionary<string, Type>();
	}
}
