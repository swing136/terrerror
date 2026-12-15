using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000077 RID: 119
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x060000EF RID: 239 RVA: 0x0000C6C0 File Offset: 0x0000BAC0
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
		internal Resources()
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x0000C6D4 File Offset: 0x0000BAD4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.Xna.Framework.Content.Pipeline.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0000C714 File Offset: 0x0000BB14
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x0000C728 File Offset: 0x0000BB28
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000C73C File Offset: 0x0000BB3C
		internal static string AssemblyReferenceWrongVersion
		{
			get
			{
				return Resources.ResourceManager.GetString("AssemblyReferenceWrongVersion", Resources.resourceCulture);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x0000C760 File Offset: 0x0000BB60
		internal static string AudioDataReadFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("AudioDataReadFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000C784 File Offset: 0x0000BB84
		internal static string AudioDurationInvalid
		{
			get
			{
				return Resources.ResourceManager.GetString("AudioDurationInvalid", Resources.resourceCulture);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000C7A8 File Offset: 0x0000BBA8
		internal static string AudioFileIsDRMProtected
		{
			get
			{
				return Resources.ResourceManager.GetString("AudioFileIsDRMProtected", Resources.resourceCulture);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x0000C7CC File Offset: 0x0000BBCC
		internal static string AudioFileOpenFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("AudioFileOpenFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x0000C7F0 File Offset: 0x0000BBF0
		internal static string AudioFormatConversionFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("AudioFormatConversionFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x0000C814 File Offset: 0x0000BC14
		internal static string AudioFormatIsUnsupported
		{
			get
			{
				return Resources.ResourceManager.GetString("AudioFormatIsUnsupported", Resources.resourceCulture);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000FA RID: 250 RVA: 0x0000C838 File Offset: 0x0000BC38
		internal static string AudioFormatReadFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("AudioFormatReadFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0000C85C File Offset: 0x0000BC5C
		internal static string AudioProcessorParameterQuality
		{
			get
			{
				return Resources.ResourceManager.GetString("AudioProcessorParameterQuality", Resources.resourceCulture);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000FC RID: 252 RVA: 0x0000C880 File Offset: 0x0000BC80
		internal static string AudioProcessorParameterQualityDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("AudioProcessorParameterQualityDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0000C8A4 File Offset: 0x0000BCA4
		internal static string BadBitmapSize
		{
			get
			{
				return Resources.ResourceManager.GetString("BadBitmapSize", Resources.resourceCulture);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000C8C8 File Offset: 0x0000BCC8
		internal static string BadGenericTypeHandler
		{
			get
			{
				return Resources.ResourceManager.GetString("BadGenericTypeHandler", Resources.resourceCulture);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000C8EC File Offset: 0x0000BCEC
		internal static string BadImporterFileExtension
		{
			get
			{
				return Resources.ResourceManager.GetString("BadImporterFileExtension", Resources.resourceCulture);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0000C910 File Offset: 0x0000BD10
		internal static string BadPixelBitmapType
		{
			get
			{
				return Resources.ResourceManager.GetString("BadPixelBitmapType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000101 RID: 257 RVA: 0x0000C934 File Offset: 0x0000BD34
		internal static string BadTextureType
		{
			get
			{
				return Resources.ResourceManager.GetString("BadTextureType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000102 RID: 258 RVA: 0x0000C958 File Offset: 0x0000BD58
		internal static string BadTypeDelegate
		{
			get
			{
				return Resources.ResourceManager.GetString("BadTypeDelegate", Resources.resourceCulture);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000103 RID: 259 RVA: 0x0000C97C File Offset: 0x0000BD7C
		internal static string BadTypeNameString
		{
			get
			{
				return Resources.ResourceManager.GetString("BadTypeNameString", Resources.resourceCulture);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000104 RID: 260 RVA: 0x0000C9A0 File Offset: 0x0000BDA0
		internal static string BadTypeOpenGeneric
		{
			get
			{
				return Resources.ResourceManager.GetString("BadTypeOpenGeneric", Resources.resourceCulture);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000C9C4 File Offset: 0x0000BDC4
		internal static string BadTypePointerOrReference
		{
			get
			{
				return Resources.ResourceManager.GetString("BadTypePointerOrReference", Resources.resourceCulture);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000106 RID: 262 RVA: 0x0000C9E8 File Offset: 0x0000BDE8
		internal static string BadVertexBufferType
		{
			get
			{
				return Resources.ResourceManager.GetString("BadVertexBufferType", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000CA0C File Offset: 0x0000BE0C
		internal static string BuildAndLoadAssetNotIntermediate
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildAndLoadAssetNotIntermediate", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000CA30 File Offset: 0x0000BE30
		internal static string BuildCancelled
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildCancelled", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000109 RID: 265 RVA: 0x0000CA54 File Offset: 0x0000BE54
		internal static string BuildLogAllUpToDate
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildLogAllUpToDate", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600010A RID: 266 RVA: 0x0000CA78 File Offset: 0x0000BE78
		internal static string BuildLogAlreadyUpToDate
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildLogAlreadyUpToDate", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000CA9C File Offset: 0x0000BE9C
		internal static string BuildLogBuilding
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildLogBuilding", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000CAC0 File Offset: 0x0000BEC0
		internal static string BuildLogCompiling
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildLogCompiling", Resources.resourceCulture);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000CAE4 File Offset: 0x0000BEE4
		internal static string BuildLogDeserializing
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildLogDeserializing", Resources.resourceCulture);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600010E RID: 270 RVA: 0x0000CB08 File Offset: 0x0000BF08
		internal static string BuildLogImporting
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildLogImporting", Resources.resourceCulture);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600010F RID: 271 RVA: 0x0000CB2C File Offset: 0x0000BF2C
		internal static string BuildLogProcessing
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildLogProcessing", Resources.resourceCulture);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000110 RID: 272 RVA: 0x0000CB50 File Offset: 0x0000BF50
		internal static string BuildLogSerializing
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildLogSerializing", Resources.resourceCulture);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000111 RID: 273 RVA: 0x0000CB74 File Offset: 0x0000BF74
		internal static string CantCreateDirectory
		{
			get
			{
				return Resources.ResourceManager.GetString("CantCreateDirectory", Resources.resourceCulture);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000112 RID: 274 RVA: 0x0000CB98 File Offset: 0x0000BF98
		internal static string CantDeduceImporterConflict
		{
			get
			{
				return Resources.ResourceManager.GetString("CantDeduceImporterConflict", Resources.resourceCulture);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000113 RID: 275 RVA: 0x0000CBBC File Offset: 0x0000BFBC
		internal static string CantDeduceImporterNoneAvailable
		{
			get
			{
				return Resources.ResourceManager.GetString("CantDeduceImporterNoneAvailable", Resources.resourceCulture);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000114 RID: 276 RVA: 0x0000CBE0 File Offset: 0x0000BFE0
		internal static string CantFindImporter
		{
			get
			{
				return Resources.ResourceManager.GetString("CantFindImporter", Resources.resourceCulture);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000115 RID: 277 RVA: 0x0000CC04 File Offset: 0x0000C004
		internal static string CantFindProcessor
		{
			get
			{
				return Resources.ResourceManager.GetString("CantFindProcessor", Resources.resourceCulture);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000116 RID: 278 RVA: 0x0000CC28 File Offset: 0x0000C028
		internal static string CantFindType
		{
			get
			{
				return Resources.ResourceManager.GetString("CantFindType", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000117 RID: 279 RVA: 0x0000CC4C File Offset: 0x0000C04C
		internal static string CantLoadPipelineAssembly
		{
			get
			{
				return Resources.ResourceManager.GetString("CantLoadPipelineAssembly", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000118 RID: 280 RVA: 0x0000CC70 File Offset: 0x0000C070
		internal static string CantLoadPipelineAssemblyOffShare
		{
			get
			{
				return Resources.ResourceManager.GetString("CantLoadPipelineAssemblyOffShare", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000119 RID: 281 RVA: 0x0000CC94 File Offset: 0x0000C094
		internal static string CantNormalizeWeights
		{
			get
			{
				return Resources.ResourceManager.GetString("CantNormalizeWeights", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600011A RID: 282 RVA: 0x0000CCB8 File Offset: 0x0000C0B8
		internal static string CantResizeMipmapChainCollection
		{
			get
			{
				return Resources.ResourceManager.GetString("CantResizeMipmapChainCollection", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600011B RID: 283 RVA: 0x0000CCDC File Offset: 0x0000C0DC
		internal static string CantSerializeMember
		{
			get
			{
				return Resources.ResourceManager.GetString("CantSerializeMember", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600011C RID: 284 RVA: 0x0000CD00 File Offset: 0x0000C100
		internal static string CantSerializeMultidimensionalArrays
		{
			get
			{
				return Resources.ResourceManager.GetString("CantSerializeMultidimensionalArrays", Resources.resourceCulture);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600011D RID: 285 RVA: 0x0000CD24 File Offset: 0x0000C124
		internal static string CantSerializeReadOnlyNull
		{
			get
			{
				return Resources.ResourceManager.GetString("CantSerializeReadOnlyNull", Resources.resourceCulture);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600011E RID: 286 RVA: 0x0000CD48 File Offset: 0x0000C148
		internal static string CantSetValueOnProcessor
		{
			get
			{
				return Resources.ResourceManager.GetString("CantSetValueOnProcessor", Resources.resourceCulture);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0000CD6C File Offset: 0x0000C16C
		internal static string CantWriteDynamicTypesInFlattenContentMode
		{
			get
			{
				return Resources.ResourceManager.GetString("CantWriteDynamicTypesInFlattenContentMode", Resources.resourceCulture);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0000CD90 File Offset: 0x0000C190
		internal static string CantWriteNullInFlattenContentMode
		{
			get
			{
				return Resources.ResourceManager.GetString("CantWriteNullInFlattenContentMode", Resources.resourceCulture);
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000CDB4 File Offset: 0x0000C1B4
		internal static string CharacterRegionStartGreaterThanEnd
		{
			get
			{
				return Resources.ResourceManager.GetString("CharacterRegionStartGreaterThanEnd", Resources.resourceCulture);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000CDD8 File Offset: 0x0000C1D8
		internal static string ChildAlreadyHasParent
		{
			get
			{
				return Resources.ResourceManager.GetString("ChildAlreadyHasParent", Resources.resourceCulture);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000CDFC File Offset: 0x0000C1FC
		internal static string CleaningContent
		{
			get
			{
				return Resources.ResourceManager.GetString("CleaningContent", Resources.resourceCulture);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0000CE20 File Offset: 0x0000C220
		internal static string CollectionArgumentContainsNull
		{
			get
			{
				return Resources.ResourceManager.GetString("CollectionArgumentContainsNull", Resources.resourceCulture);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000CE44 File Offset: 0x0000C244
		internal static string CompiledAssetFilenameConflict
		{
			get
			{
				return Resources.ResourceManager.GetString("CompiledAssetFilenameConflict", Resources.resourceCulture);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000CE68 File Offset: 0x0000C268
		internal static string CompressionError
		{
			get
			{
				return Resources.ResourceManager.GetString("CompressionError", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000CE8C File Offset: 0x0000C28C
		internal static string ContentPipelineException
		{
			get
			{
				return Resources.ResourceManager.GetString("ContentPipelineException", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000CEB0 File Offset: 0x0000C2B0
		internal static string ContentPipelineInnerException
		{
			get
			{
				return Resources.ResourceManager.GetString("ContentPipelineInnerException", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000CED4 File Offset: 0x0000C2D4
		internal static string ConvertBitmapException
		{
			get
			{
				return Resources.ResourceManager.GetString("ConvertBitmapException", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600012A RID: 298 RVA: 0x0000CEF8 File Offset: 0x0000C2F8
		internal static string ConvertBitmapTypeNotBitmapContent
		{
			get
			{
				return Resources.ResourceManager.GetString("ConvertBitmapTypeNotBitmapContent", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000CF1C File Offset: 0x0000C31C
		internal static string ConvertBitmapTypeNotConstructable
		{
			get
			{
				return Resources.ResourceManager.GetString("ConvertBitmapTypeNotConstructable", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600012C RID: 300 RVA: 0x0000CF40 File Offset: 0x0000C340
		internal static string ConvertWeightsOutputAlreadyExists
		{
			get
			{
				return Resources.ResourceManager.GetString("ConvertWeightsOutputAlreadyExists", Resources.resourceCulture);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000CF64 File Offset: 0x0000C364
		internal static string CreateVertexBufferBadType
		{
			get
			{
				return Resources.ResourceManager.GetString("CreateVertexBufferBadType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600012E RID: 302 RVA: 0x0000CF88 File Offset: 0x0000C388
		internal static string CreateVertexBufferBadUsage
		{
			get
			{
				return Resources.ResourceManager.GetString("CreateVertexBufferBadUsage", Resources.resourceCulture);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000CFAC File Offset: 0x0000C3AC
		internal static string DeserializerConstructedNewInstance
		{
			get
			{
				return Resources.ResourceManager.GetString("DeserializerConstructedNewInstance", Resources.resourceCulture);
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000CFD0 File Offset: 0x0000C3D0
		internal static string DeserializerReturnedNull
		{
			get
			{
				return Resources.ResourceManager.GetString("DeserializerReturnedNull", Resources.resourceCulture);
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000CFF4 File Offset: 0x0000C3F4
		internal static string DuplicateBoneName
		{
			get
			{
				return Resources.ResourceManager.GetString("DuplicateBoneName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000132 RID: 306 RVA: 0x0000D018 File Offset: 0x0000C418
		internal static string DuplicateID
		{
			get
			{
				return Resources.ResourceManager.GetString("DuplicateID", Resources.resourceCulture);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000D03C File Offset: 0x0000C43C
		internal static string DuplicateImporter
		{
			get
			{
				return Resources.ResourceManager.GetString("DuplicateImporter", Resources.resourceCulture);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000134 RID: 308 RVA: 0x0000D060 File Offset: 0x0000C460
		internal static string DuplicateProcessor
		{
			get
			{
				return Resources.ResourceManager.GetString("DuplicateProcessor", Resources.resourceCulture);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000D084 File Offset: 0x0000C484
		internal static string DuplicateSkeleton
		{
			get
			{
				return Resources.ResourceManager.GetString("DuplicateSkeleton", Resources.resourceCulture);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000136 RID: 310 RVA: 0x0000D0A8 File Offset: 0x0000C4A8
		internal static string DuplicateTypeHandler
		{
			get
			{
				return Resources.ResourceManager.GetString("DuplicateTypeHandler", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000D0CC File Offset: 0x0000C4CC
		internal static string DuplicateVertexChannel
		{
			get
			{
				return Resources.ResourceManager.GetString("DuplicateVertexChannel", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000138 RID: 312 RVA: 0x0000D0F0 File Offset: 0x0000C4F0
		internal static string DuplicateVertexElement
		{
			get
			{
				return Resources.ResourceManager.GetString("DuplicateVertexElement", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000D114 File Offset: 0x0000C514
		internal static string DuplicateXmlTypeName
		{
			get
			{
				return Resources.ResourceManager.GetString("DuplicateXmlTypeName", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600013A RID: 314 RVA: 0x0000D138 File Offset: 0x0000C538
		internal static string EffectPostProcessorInvalidEffectFormat
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectPostProcessorInvalidEffectFormat", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600013B RID: 315 RVA: 0x0000D15C File Offset: 0x0000C55C
		internal static string EffectPostProcessorInvalidSamplerIndex
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectPostProcessorInvalidSamplerIndex", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600013C RID: 316 RVA: 0x0000D180 File Offset: 0x0000C580
		internal static string EffectPostProcessorInvalidStateValue
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectPostProcessorInvalidStateValue", Resources.resourceCulture);
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600013D RID: 317 RVA: 0x0000D1A4 File Offset: 0x0000C5A4
		internal static string EffectPostProcessorObsoleteStateUsed
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectPostProcessorObsoleteStateUsed", Resources.resourceCulture);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600013E RID: 318 RVA: 0x0000D1C8 File Offset: 0x0000C5C8
		internal static string EffectPostProcessorUnknownEffectState
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectPostProcessorUnknownEffectState", Resources.resourceCulture);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600013F RID: 319 RVA: 0x0000D1EC File Offset: 0x0000C5EC
		internal static string EffectProcessorDisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectProcessorDisplayName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000140 RID: 320 RVA: 0x0000D210 File Offset: 0x0000C610
		internal static string EffectProcessorErrorCompilingEffect
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectProcessorErrorCompilingEffect", Resources.resourceCulture);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000D234 File Offset: 0x0000C634
		internal static string EffectProcessorParameterDebugMode
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectProcessorParameterDebugMode", Resources.resourceCulture);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000142 RID: 322 RVA: 0x0000D258 File Offset: 0x0000C658
		internal static string EffectProcessorParameterDebugModeDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectProcessorParameterDebugModeDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000D27C File Offset: 0x0000C67C
		internal static string EffectProcessorParameterDefineProperty
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectProcessorParameterDefineProperty", Resources.resourceCulture);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000144 RID: 324 RVA: 0x0000D2A0 File Offset: 0x0000C6A0
		internal static string EffectProcessorParameterDefinePropertyDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectProcessorParameterDefinePropertyDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000D2C4 File Offset: 0x0000C6C4
		internal static string EffectProcessorWarningCompilingEffect
		{
			get
			{
				return Resources.ResourceManager.GetString("EffectProcessorWarningCompilingEffect", Resources.resourceCulture);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000146 RID: 326 RVA: 0x0000D2E8 File Offset: 0x0000C6E8
		internal static string ElementNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ElementNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0000D30C File Offset: 0x0000C70C
		internal static string ErrorCreatingFont
		{
			get
			{
				return Resources.ResourceManager.GetString("ErrorCreatingFont", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0000D330 File Offset: 0x0000C730
		internal static string FileCloseFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("FileCloseFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000D354 File Offset: 0x0000C754
		internal static string FilenameNotAbsolute
		{
			get
			{
				return Resources.ResourceManager.GetString("FilenameNotAbsolute", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600014A RID: 330 RVA: 0x0000D378 File Offset: 0x0000C778
		internal static string FileNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("FileNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0000D39C File Offset: 0x0000C79C
		internal static string FontDescriptionImporterDisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString("FontDescriptionImporterDisplayName", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000D3C0 File Offset: 0x0000C7C0
		internal static string FontDescriptionNameCannotBeNullOrEmpty
		{
			get
			{
				return Resources.ResourceManager.GetString("FontDescriptionNameCannotBeNullOrEmpty", Resources.resourceCulture);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000D3E4 File Offset: 0x0000C7E4
		internal static string FontDescriptionProcessorDisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString("FontDescriptionProcessorDisplayName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000D408 File Offset: 0x0000C808
		internal static string FontDescriptionSizeMustBeGreaterThanZero
		{
			get
			{
				return Resources.ResourceManager.GetString("FontDescriptionSizeMustBeGreaterThanZero", Resources.resourceCulture);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600014F RID: 335 RVA: 0x0000D42C File Offset: 0x0000C82C
		internal static string FontNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("FontNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0000D450 File Offset: 0x0000C850
		internal static string FontProcessorGlyphAndUnicode
		{
			get
			{
				return Resources.ResourceManager.GetString("FontProcessorGlyphAndUnicode", Resources.resourceCulture);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0000D474 File Offset: 0x0000C874
		internal static string FontProcessorMissingGlyphsWarning
		{
			get
			{
				return Resources.ResourceManager.GetString("FontProcessorMissingGlyphsWarning", Resources.resourceCulture);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000152 RID: 338 RVA: 0x0000D498 File Offset: 0x0000C898
		internal static string FontTextureProcessor_MultipleIndicesSameChar
		{
			get
			{
				return Resources.ResourceManager.GetString("FontTextureProcessor_MultipleIndicesSameChar", Resources.resourceCulture);
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0000D4BC File Offset: 0x0000C8BC
		internal static string FontTextureProcessorDisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString("FontTextureProcessorDisplayName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000154 RID: 340 RVA: 0x0000D4E0 File Offset: 0x0000C8E0
		internal static string FontTextureProcessorParameterFirstCharacter
		{
			get
			{
				return Resources.ResourceManager.GetString("FontTextureProcessorParameterFirstCharacter", Resources.resourceCulture);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000D504 File Offset: 0x0000C904
		internal static string FontTextureProcessorParameterFirstCharacterDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("FontTextureProcessorParameterFirstCharacterDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0000D528 File Offset: 0x0000C928
		internal static string FoundCyclicReference
		{
			get
			{
				return Resources.ResourceManager.GetString("FoundCyclicReference", Resources.resourceCulture);
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000D54C File Offset: 0x0000C94C
		internal static string FragmentIdentifier
		{
			get
			{
				return Resources.ResourceManager.GetString("FragmentIdentifier", Resources.resourceCulture);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000158 RID: 344 RVA: 0x0000D570 File Offset: 0x0000C970
		internal static string GlyphPackerNoGlyphs
		{
			get
			{
				return Resources.ResourceManager.GetString("GlyphPackerNoGlyphs", Resources.resourceCulture);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000D594 File Offset: 0x0000C994
		internal static string IndirectPositionCollectionHasNoParent
		{
			get
			{
				return Resources.ResourceManager.GetString("IndirectPositionCollectionHasNoParent", Resources.resourceCulture);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600015A RID: 346 RVA: 0x0000D5B8 File Offset: 0x0000C9B8
		internal static string IndirectPositionCollectionIsReadOnly
		{
			get
			{
				return Resources.ResourceManager.GetString("IndirectPositionCollectionIsReadOnly", Resources.resourceCulture);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600015B RID: 347 RVA: 0x0000D5DC File Offset: 0x0000C9DC
		internal static string IntermediateDirectoryInvalid
		{
			get
			{
				return Resources.ResourceManager.GetString("IntermediateDirectoryInvalid", Resources.resourceCulture);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600015C RID: 348 RVA: 0x0000D600 File Offset: 0x0000CA00
		internal static string IntermediateDirectoryNullOrEmpty
		{
			get
			{
				return Resources.ResourceManager.GetString("IntermediateDirectoryNullOrEmpty", Resources.resourceCulture);
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000D624 File Offset: 0x0000CA24
		internal static string InteropFailedCreateD3D
		{
			get
			{
				return Resources.ResourceManager.GetString("InteropFailedCreateD3D", Resources.resourceCulture);
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000D648 File Offset: 0x0000CA48
		internal static string InteropFailedCreateD3DDevice
		{
			get
			{
				return Resources.ResourceManager.GetString("InteropFailedCreateD3DDevice", Resources.resourceCulture);
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000D66C File Offset: 0x0000CA6C
		internal static string InteropFailedCreateDummyWindow
		{
			get
			{
				return Resources.ResourceManager.GetString("InteropFailedCreateDummyWindow", Resources.resourceCulture);
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000160 RID: 352 RVA: 0x0000D690 File Offset: 0x0000CA90
		internal static string InvalidAssemblyName
		{
			get
			{
				return Resources.ResourceManager.GetString("InvalidAssemblyName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000D6B4 File Offset: 0x0000CAB4
		internal static string InvalidAssetName
		{
			get
			{
				return Resources.ResourceManager.GetString("InvalidAssetName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0000D6D8 File Offset: 0x0000CAD8
		internal static string InvalidEnumValue
		{
			get
			{
				return Resources.ResourceManager.GetString("InvalidEnumValue", Resources.resourceCulture);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000D6FC File Offset: 0x0000CAFC
		internal static string InvalidFilename
		{
			get
			{
				return Resources.ResourceManager.GetString("InvalidFilename", Resources.resourceCulture);
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0000D720 File Offset: 0x0000CB20
		internal static string InvalidTargetPlatform
		{
			get
			{
				return Resources.ResourceManager.GetString("InvalidTargetPlatform", Resources.resourceCulture);
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0000D744 File Offset: 0x0000CB44
		internal static string InvalidTargetProfile
		{
			get
			{
				return Resources.ResourceManager.GetString("InvalidTargetProfile", Resources.resourceCulture);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0000D768 File Offset: 0x0000CB68
		internal static string InvalidVideoContent
		{
			get
			{
				return Resources.ResourceManager.GetString("InvalidVideoContent", Resources.resourceCulture);
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0000D78C File Offset: 0x0000CB8C
		internal static string MaterialProcessorBadTypeForEffectParameter
		{
			get
			{
				return Resources.ResourceManager.GetString("MaterialProcessorBadTypeForEffectParameter", Resources.resourceCulture);
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000D7B0 File Offset: 0x0000CBB0
		internal static string MaterialProcessorEffectMaterialContentFilenameNullOrEmpty
		{
			get
			{
				return Resources.ResourceManager.GetString("MaterialProcessorEffectMaterialContentFilenameNullOrEmpty", Resources.resourceCulture);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000D7D4 File Offset: 0x0000CBD4
		internal static string MaterialProcessorEffectMaterialDoesntHaveEffect
		{
			get
			{
				return Resources.ResourceManager.GetString("MaterialProcessorEffectMaterialDoesntHaveEffect", Resources.resourceCulture);
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600016A RID: 362 RVA: 0x0000D7F8 File Offset: 0x0000CBF8
		internal static string MaterialProcessorParameterColorKeyColorDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("MaterialProcessorParameterColorKeyColorDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000D81C File Offset: 0x0000CC1C
		internal static string MaterialProcessorParameterColorKeyEnabledDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("MaterialProcessorParameterColorKeyEnabledDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000D840 File Offset: 0x0000CC40
		internal static string MaterialProcessorParameterDefaultEffect
		{
			get
			{
				return Resources.ResourceManager.GetString("MaterialProcessorParameterDefaultEffect", Resources.resourceCulture);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000D864 File Offset: 0x0000CC64
		internal static string MaterialProcessorParameterDefaultEffectDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("MaterialProcessorParameterDefaultEffectDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0000D888 File Offset: 0x0000CC88
		internal static string MaterialProcessorParameterGenerateMipmapsDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("MaterialProcessorParameterGenerateMipmapsDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000D8AC File Offset: 0x0000CCAC
		internal static string MaterialProcessorParameterPremultiplyTextureAlphaDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("MaterialProcessorParameterPremultiplyTextureAlphaDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0000D8D0 File Offset: 0x0000CCD0
		internal static string MaterialProcessorParameterResizeTexturesToPowerOfTwoDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("MaterialProcessorParameterResizeTexturesToPowerOfTwoDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0000D8F4 File Offset: 0x0000CCF4
		internal static string MeshBuilderInFinishedState
		{
			get
			{
				return Resources.ResourceManager.GetString("MeshBuilderInFinishedState", Resources.resourceCulture);
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000D918 File Offset: 0x0000CD18
		internal static string MeshBuilderNotInSetupState
		{
			get
			{
				return Resources.ResourceManager.GetString("MeshBuilderNotInSetupState", Resources.resourceCulture);
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000173 RID: 371 RVA: 0x0000D93C File Offset: 0x0000CD3C
		internal static string MeshBuilderTypesDoNotMatch
		{
			get
			{
				return Resources.ResourceManager.GetString("MeshBuilderTypesDoNotMatch", Resources.resourceCulture);
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0000D960 File Offset: 0x0000CD60
		internal static string MeshBuilderWrongNumberOfIndices
		{
			get
			{
				return Resources.ResourceManager.GetString("MeshBuilderWrongNumberOfIndices", Resources.resourceCulture);
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0000D984 File Offset: 0x0000CD84
		internal static string MissingAttribute
		{
			get
			{
				return Resources.ResourceManager.GetString("MissingAttribute", Resources.resourceCulture);
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0000D9A8 File Offset: 0x0000CDA8
		internal static string MissingExternalReference
		{
			get
			{
				return Resources.ResourceManager.GetString("MissingExternalReference", Resources.resourceCulture);
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000D9CC File Offset: 0x0000CDCC
		internal static string MissingNativeDependency
		{
			get
			{
				return Resources.ResourceManager.GetString("MissingNativeDependency", Resources.resourceCulture);
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0000D9F0 File Offset: 0x0000CDF0
		internal static string MissingResource
		{
			get
			{
				return Resources.ResourceManager.GetString("MissingResource", Resources.resourceCulture);
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000DA14 File Offset: 0x0000CE14
		internal static string MobileNoEffects
		{
			get
			{
				return Resources.ResourceManager.GetString("MobileNoEffects", Resources.resourceCulture);
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000DA38 File Offset: 0x0000CE38
		internal static string MobileNoXact
		{
			get
			{
				return Resources.ResourceManager.GetString("MobileNoXact", Resources.resourceCulture);
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600017B RID: 379 RVA: 0x0000DA5C File Offset: 0x0000CE5C
		internal static string ModelProcessorDisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorDisplayName", Resources.resourceCulture);
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000DA80 File Offset: 0x0000CE80
		internal static string ModelProcessorParameterColorKeyColorDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterColorKeyColorDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600017D RID: 381 RVA: 0x0000DAA4 File Offset: 0x0000CEA4
		internal static string ModelProcessorParameterColorKeyEnabledDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterColorKeyEnabledDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000DAC8 File Offset: 0x0000CEC8
		internal static string ModelProcessorParameterGenerateMipmapsDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterGenerateMipmapsDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000DAEC File Offset: 0x0000CEEC
		internal static string ModelProcessorParameterGenerateTangentFrames
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterGenerateTangentFrames", Resources.resourceCulture);
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0000DB10 File Offset: 0x0000CF10
		internal static string ModelProcessorParameterGenerateTangentFramesDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterGenerateTangentFramesDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000DB34 File Offset: 0x0000CF34
		internal static string ModelProcessorParameterPremultiplyTextureAlpha
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterPremultiplyTextureAlpha", Resources.resourceCulture);
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000DB58 File Offset: 0x0000CF58
		internal static string ModelProcessorParameterPremultiplyTextureAlphaDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterPremultiplyTextureAlphaDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000183 RID: 387 RVA: 0x0000DB7C File Offset: 0x0000CF7C
		internal static string ModelProcessorParameterPremultiplyVertexColors
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterPremultiplyVertexColors", Resources.resourceCulture);
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0000DBA0 File Offset: 0x0000CFA0
		internal static string ModelProcessorParameterPremultiplyVertexColorsDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterPremultiplyVertexColorsDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000DBC4 File Offset: 0x0000CFC4
		internal static string ModelProcessorParameterResizeTexturesToPowerOfTwo
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterResizeTexturesToPowerOfTwo", Resources.resourceCulture);
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000DBE8 File Offset: 0x0000CFE8
		internal static string ModelProcessorParameterResizeTexturesToPowerOfTwoDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterResizeTexturesToPowerOfTwoDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000DC0C File Offset: 0x0000D00C
		internal static string ModelProcessorParameterScale
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterScale", Resources.resourceCulture);
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000DC30 File Offset: 0x0000D030
		internal static string ModelProcessorParameterScaleDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterScaleDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000189 RID: 393 RVA: 0x0000DC54 File Offset: 0x0000D054
		internal static string ModelProcessorParameterSwapWindingOrder
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterSwapWindingOrder", Resources.resourceCulture);
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0000DC78 File Offset: 0x0000D078
		internal static string ModelProcessorParameterSwapWindingOrderDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterSwapWindingOrderDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000DC9C File Offset: 0x0000D09C
		internal static string ModelProcessorParameterXAxisRotation
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterXAxisRotation", Resources.resourceCulture);
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000DCC0 File Offset: 0x0000D0C0
		internal static string ModelProcessorParameterXAxisRotationDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterXAxisRotationDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000DCE4 File Offset: 0x0000D0E4
		internal static string ModelProcessorParameterYAxisRotation
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterYAxisRotation", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0000DD08 File Offset: 0x0000D108
		internal static string ModelProcessorParameterYAxisRotationDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterYAxisRotationDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600018F RID: 399 RVA: 0x0000DD2C File Offset: 0x0000D12C
		internal static string ModelProcessorParameterZAxisRotation
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterZAxisRotation", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000DD50 File Offset: 0x0000D150
		internal static string ModelProcessorParameterZAxisRotationDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelProcessorParameterZAxisRotationDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000191 RID: 401 RVA: 0x0000DD74 File Offset: 0x0000D174
		internal static string ModelsNotSupportedOnPlatform
		{
			get
			{
				return Resources.ResourceManager.GetString("ModelsNotSupportedOnPlatform", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000DD98 File Offset: 0x0000D198
		internal static string NoDefaultConstructor
		{
			get
			{
				return Resources.ResourceManager.GetString("NoDefaultConstructor", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000193 RID: 403 RVA: 0x0000DDBC File Offset: 0x0000D1BC
		internal static string NoLoopInAudioFile
		{
			get
			{
				return Resources.ResourceManager.GetString("NoLoopInAudioFile", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000194 RID: 404 RVA: 0x0000DDE0 File Offset: 0x0000D1E0
		internal static string NoRegistryPermissions
		{
			get
			{
				return Resources.ResourceManager.GetString("NoRegistryPermissions", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000DE04 File Offset: 0x0000D204
		internal static string NormalWrongType
		{
			get
			{
				return Resources.ResourceManager.GetString("NormalWrongType", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000196 RID: 406 RVA: 0x0000DE28 File Offset: 0x0000D228
		internal static string NotACollectionType
		{
			get
			{
				return Resources.ResourceManager.GetString("NotACollectionType", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000DE4C File Offset: 0x0000D24C
		internal static string NotEnoughEntriesInXmlList
		{
			get
			{
				return Resources.ResourceManager.GetString("NotEnoughEntriesInXmlList", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000198 RID: 408 RVA: 0x0000DE70 File Offset: 0x0000D270
		internal static string NotIntermediateXml
		{
			get
			{
				return Resources.ResourceManager.GetString("NotIntermediateXml", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000DE94 File Offset: 0x0000D294
		internal static string NullCompiledEffect
		{
			get
			{
				return Resources.ResourceManager.GetString("NullCompiledEffect", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600019A RID: 410 RVA: 0x0000DEB8 File Offset: 0x0000D2B8
		internal static string NullElementName
		{
			get
			{
				return Resources.ResourceManager.GetString("NullElementName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000DEDC File Offset: 0x0000D2DC
		internal static string NullElementNotAllowed
		{
			get
			{
				return Resources.ResourceManager.GetString("NullElementNotAllowed", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600019C RID: 412 RVA: 0x0000DF00 File Offset: 0x0000D300
		internal static string NullVertexChannelEntry
		{
			get
			{
				return Resources.ResourceManager.GetString("NullVertexChannelEntry", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000DF24 File Offset: 0x0000D324
		internal static string NullXnaFrameworkVersion
		{
			get
			{
				return Resources.ResourceManager.GetString("NullXnaFrameworkVersion", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000DF48 File Offset: 0x0000D348
		internal static string PassThroughProcessorDisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString("PassThroughProcessorDisplayName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0000DF6C File Offset: 0x0000D36C
		internal static string PathTooLong
		{
			get
			{
				return Resources.ResourceManager.GetString("PathTooLong", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000DF90 File Offset: 0x0000D390
		internal static string ProcessorParametersDictionaryContainsWeirdEntry
		{
			get
			{
				return Resources.ResourceManager.GetString("ProcessorParametersDictionaryContainsWeirdEntry", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x0000DFB4 File Offset: 0x0000D3B4
		internal static string ProfileAspectRatio
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileAspectRatio", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000DFD8 File Offset: 0x0000D3D8
		internal static string ProfileFeatureNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileFeatureNotSupported", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000DFFC File Offset: 0x0000D3FC
		internal static string ProfileFormatNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileFormatNotSupported", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000E020 File Offset: 0x0000D420
		internal static string ProfileMaxPrimitiveCount
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileMaxPrimitiveCount", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000E044 File Offset: 0x0000D444
		internal static string ProfileMaxVertexElements
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileMaxVertexElements", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000E068 File Offset: 0x0000D468
		internal static string ProfileMaxVertexStride
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileMaxVertexStride", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000E08C File Offset: 0x0000D48C
		internal static string ProfileNoIndexElementSize32
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileNoIndexElementSize32", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000E0B0 File Offset: 0x0000D4B0
		internal static string ProfileNoSeparateAlphaBlend
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileNoSeparateAlphaBlend", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000E0D4 File Offset: 0x0000D4D4
		internal static string ProfileNotPowerOfTwo
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileNotPowerOfTwo", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000E0F8 File Offset: 0x0000D4F8
		internal static string ProfileNotPowerOfTwoDXT
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileNotPowerOfTwoDXT", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001AB RID: 427 RVA: 0x0000E11C File Offset: 0x0000D51C
		internal static string ProfileNotPowerOfTwoMipped
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileNotPowerOfTwoMipped", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060001AC RID: 428 RVA: 0x0000E140 File Offset: 0x0000D540
		internal static string ProfilePixelShaderModel
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfilePixelShaderModel", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000E164 File Offset: 0x0000D564
		internal static string ProfileTooBig
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileTooBig", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000E188 File Offset: 0x0000D588
		internal static string ProfileVertexShaderModel
		{
			get
			{
				return Resources.ResourceManager.GetString("ProfileVertexShaderModel", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000E1AC File Offset: 0x0000D5AC
		internal static string ReadOnlySharedResource
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadOnlySharedResource", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000E1D0 File Offset: 0x0000D5D0
		internal static string RebuildAll
		{
			get
			{
				return Resources.ResourceManager.GetString("RebuildAll", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x0000E1F4 File Offset: 0x0000D5F4
		internal static string RebuildBecauseAssembliesChanged
		{
			get
			{
				return Resources.ResourceManager.GetString("RebuildBecauseAssembliesChanged", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000E218 File Offset: 0x0000D618
		internal static string RebuildBecauseAssemblyChanged
		{
			get
			{
				return Resources.ResourceManager.GetString("RebuildBecauseAssemblyChanged", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000E23C File Offset: 0x0000D63C
		internal static string RebuildBecauseCantLoadCache
		{
			get
			{
				return Resources.ResourceManager.GetString("RebuildBecauseCantLoadCache", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x0000E260 File Offset: 0x0000D660
		internal static string RebuildBecauseSettingsChanged
		{
			get
			{
				return Resources.ResourceManager.GetString("RebuildBecauseSettingsChanged", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000E284 File Offset: 0x0000D684
		internal static string RebuildDirtyDependency
		{
			get
			{
				return Resources.ResourceManager.GetString("RebuildDirtyDependency", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x0000E2A8 File Offset: 0x0000D6A8
		internal static string RebuildMissingOutput
		{
			get
			{
				return Resources.ResourceManager.GetString("RebuildMissingOutput", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000E2CC File Offset: 0x0000D6CC
		internal static string RebuildNewAsset
		{
			get
			{
				return Resources.ResourceManager.GetString("RebuildNewAsset", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x0000E2F0 File Offset: 0x0000D6F0
		internal static string RebuildNotBuilt
		{
			get
			{
				return Resources.ResourceManager.GetString("RebuildNotBuilt", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000E314 File Offset: 0x0000D714
		internal static string RebuildReferenceRenamed
		{
			get
			{
				return Resources.ResourceManager.GetString("RebuildReferenceRenamed", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001BA RID: 442 RVA: 0x0000E338 File Offset: 0x0000D738
		internal static string RegistryError
		{
			get
			{
				return Resources.ResourceManager.GetString("RegistryError", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000E35C File Offset: 0x0000D75C
		internal static string RequiredVertexChannelNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("RequiredVertexChannelNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001BC RID: 444 RVA: 0x0000E380 File Offset: 0x0000D780
		internal static string SetPixelDataBadSourceDataLength
		{
			get
			{
				return Resources.ResourceManager.GetString("SetPixelDataBadSourceDataLength", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000E3A4 File Offset: 0x0000D7A4
		internal static string ShaderSizeAluOps
		{
			get
			{
				return Resources.ResourceManager.GetString("ShaderSizeAluOps", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060001BE RID: 446 RVA: 0x0000E3C8 File Offset: 0x0000D7C8
		internal static string ShaderSizeBoolConstants
		{
			get
			{
				return Resources.ResourceManager.GetString("ShaderSizeBoolConstants", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000E3EC File Offset: 0x0000D7EC
		internal static string ShaderSizeError
		{
			get
			{
				return Resources.ResourceManager.GetString("ShaderSizeError", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000E410 File Offset: 0x0000D810
		internal static string ShaderSizeFloatConstants
		{
			get
			{
				return Resources.ResourceManager.GetString("ShaderSizeFloatConstants", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000E434 File Offset: 0x0000D834
		internal static string ShaderSizeIntConstants
		{
			get
			{
				return Resources.ResourceManager.GetString("ShaderSizeIntConstants", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000E458 File Offset: 0x0000D858
		internal static string ShaderSizeOps
		{
			get
			{
				return Resources.ResourceManager.GetString("ShaderSizeOps", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000E47C File Offset: 0x0000D87C
		internal static string ShaderSizeTexOps
		{
			get
			{
				return Resources.ResourceManager.GetString("ShaderSizeTexOps", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000E4A0 File Offset: 0x0000D8A0
		internal static string SkeletonNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("SkeletonNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000E4C4 File Offset: 0x0000D8C4
		internal static string SkinningButNoWeights
		{
			get
			{
				return Resources.ResourceManager.GetString("SkinningButNoWeights", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000E4E8 File Offset: 0x0000D8E8
		internal static string SongProcessorDisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString("SongProcessorDisplayName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000E50C File Offset: 0x0000D90C
		internal static string SongProcessorUnsupportedFormat
		{
			get
			{
				return Resources.ResourceManager.GetString("SongProcessorUnsupportedFormat", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000E530 File Offset: 0x0000D930
		internal static string SoundEffectProcessorDisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString("SoundEffectProcessorDisplayName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000E554 File Offset: 0x0000D954
		internal static string SoundEffectProcessorUnsupportedFormat
		{
			get
			{
				return Resources.ResourceManager.GetString("SoundEffectProcessorUnsupportedFormat", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000E578 File Offset: 0x0000D978
		internal static string SourceAssetNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("SourceAssetNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000E59C File Offset: 0x0000D99C
		internal static string String1
		{
			get
			{
				return Resources.ResourceManager.GetString("String1", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000E5C0 File Offset: 0x0000D9C0
		internal static string TextureButNoTextureCoordinates
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureButNoTextureCoordinates", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000E5E4 File Offset: 0x0000D9E4
		internal static string TextureCoordinateWrongType
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureCoordinateWrongType", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0000E608 File Offset: 0x0000DA08
		internal static string TextureProcessorDisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorDisplayName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000E62C File Offset: 0x0000DA2C
		internal static string TextureProcessorObsolete
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorObsolete", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000E650 File Offset: 0x0000DA50
		internal static string TextureProcessorParameterColorKeyColor
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterColorKeyColor", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000E674 File Offset: 0x0000DA74
		internal static string TextureProcessorParameterColorKeyColorDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterColorKeyColorDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000E698 File Offset: 0x0000DA98
		internal static string TextureProcessorParameterColorKeyEnabled
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterColorKeyEnabled", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000E6BC File Offset: 0x0000DABC
		internal static string TextureProcessorParameterColorKeyEnabledDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterColorKeyEnabledDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000E6E0 File Offset: 0x0000DAE0
		internal static string TextureProcessorParameterGenerateMipmaps
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterGenerateMipmaps", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000E704 File Offset: 0x0000DB04
		internal static string TextureProcessorParameterGenerateMipmapsDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterGenerateMipmapsDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000E728 File Offset: 0x0000DB28
		internal static string TextureProcessorParameterPremultiplyAlpha
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterPremultiplyAlpha", Resources.resourceCulture);
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000E74C File Offset: 0x0000DB4C
		internal static string TextureProcessorParameterPremultiplyAlphaDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterPremultiplyAlphaDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000E770 File Offset: 0x0000DB70
		internal static string TextureProcessorParameterResizeToPowerOfTwo
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterResizeToPowerOfTwo", Resources.resourceCulture);
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000E794 File Offset: 0x0000DB94
		internal static string TextureProcessorParameterResizeToPowerOfTwoDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterResizeToPowerOfTwoDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000E7B8 File Offset: 0x0000DBB8
		internal static string TextureProcessorParameterTextureFormat
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterTextureFormat", Resources.resourceCulture);
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000E7DC File Offset: 0x0000DBDC
		internal static string TextureProcessorParameterTextureFormatDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("TextureProcessorParameterTextureFormatDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000E800 File Offset: 0x0000DC00
		internal static string TooManyBones
		{
			get
			{
				return Resources.ResourceManager.GetString("TooManyBones", Resources.resourceCulture);
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000E824 File Offset: 0x0000DC24
		internal static string TooManyEntriesInXmlList
		{
			get
			{
				return Resources.ResourceManager.GetString("TooManyEntriesInXmlList", Resources.resourceCulture);
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0000E848 File Offset: 0x0000DC48
		internal static string TypeScannerError
		{
			get
			{
				return Resources.ResourceManager.GetString("TypeScannerError", Resources.resourceCulture);
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000E86C File Offset: 0x0000DC6C
		internal static string UnknownDeserializationType
		{
			get
			{
				return Resources.ResourceManager.GetString("UnknownDeserializationType", Resources.resourceCulture);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000E890 File Offset: 0x0000DC90
		internal static string ValidateCubemapNotSquare
		{
			get
			{
				return Resources.ResourceManager.GetString("ValidateCubemapNotSquare", Resources.resourceCulture);
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000E8B4 File Offset: 0x0000DCB4
		internal static string ValidateTextureBadDxtSize
		{
			get
			{
				return Resources.ResourceManager.GetString("ValidateTextureBadDxtSize", Resources.resourceCulture);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000E8D8 File Offset: 0x0000DCD8
		internal static string ValidateTextureNoFaces
		{
			get
			{
				return Resources.ResourceManager.GetString("ValidateTextureNoFaces", Resources.resourceCulture);
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000E8FC File Offset: 0x0000DCFC
		internal static string ValidateTextureNoMipmaps
		{
			get
			{
				return Resources.ResourceManager.GetString("ValidateTextureNoMipmaps", Resources.resourceCulture);
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000E920 File Offset: 0x0000DD20
		internal static string ValidateTexturePartialMipChain
		{
			get
			{
				return Resources.ResourceManager.GetString("ValidateTexturePartialMipChain", Resources.resourceCulture);
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000E944 File Offset: 0x0000DD44
		internal static string ValidateTextureTooManyMipmaps
		{
			get
			{
				return Resources.ResourceManager.GetString("ValidateTextureTooManyMipmaps", Resources.resourceCulture);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000E968 File Offset: 0x0000DD68
		internal static string ValidateTextureWrongMipCount
		{
			get
			{
				return Resources.ResourceManager.GetString("ValidateTextureWrongMipCount", Resources.resourceCulture);
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000E98C File Offset: 0x0000DD8C
		internal static string ValidateTextureWrongSize
		{
			get
			{
				return Resources.ResourceManager.GetString("ValidateTextureWrongSize", Resources.resourceCulture);
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000E9B0 File Offset: 0x0000DDB0
		internal static string ValidateTextureWrongType
		{
			get
			{
				return Resources.ResourceManager.GetString("ValidateTextureWrongType", Resources.resourceCulture);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000E9D4 File Offset: 0x0000DDD4
		internal static string ValidateVolumeWrongMipCount
		{
			get
			{
				return Resources.ResourceManager.GetString("ValidateVolumeWrongMipCount", Resources.resourceCulture);
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000E9F8 File Offset: 0x0000DDF8
		internal static string VectorConverterInvalidType
		{
			get
			{
				return Resources.ResourceManager.GetString("VectorConverterInvalidType", Resources.resourceCulture);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000EA1C File Offset: 0x0000DE1C
		internal static string VertexBufferSizeNotMultipleOfStride
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexBufferSizeNotMultipleOfStride", Resources.resourceCulture);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060001EC RID: 492 RVA: 0x0000EA40 File Offset: 0x0000DE40
		internal static string VertexChannelAddWrongType
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexChannelAddWrongType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000EA64 File Offset: 0x0000DE64
		internal static string VertexChannelAlreadyExists
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexChannelAlreadyExists", Resources.resourceCulture);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060001EE RID: 494 RVA: 0x0000EA88 File Offset: 0x0000DE88
		internal static string VertexChannelCollectionAddViaInterface
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexChannelCollectionAddViaInterface", Resources.resourceCulture);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000EAAC File Offset: 0x0000DEAC
		internal static string VertexChannelIsFixedSize
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexChannelIsFixedSize", Resources.resourceCulture);
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000EAD0 File Offset: 0x0000DED0
		internal static string VertexChannelNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexChannelNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000EAF4 File Offset: 0x0000DEF4
		internal static string VertexChannelWrongContentType
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexChannelWrongContentType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000EB18 File Offset: 0x0000DF18
		internal static string VertexContentPositionIndexOutOfRange
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexContentPositionIndexOutOfRange", Resources.resourceCulture);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000EB3C File Offset: 0x0000DF3C
		internal static string VertexElementBadUsage
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexElementBadUsage", Resources.resourceCulture);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000EB60 File Offset: 0x0000DF60
		internal static string VertexElementOffsetNotMultipleFour
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexElementOffsetNotMultipleFour", Resources.resourceCulture);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000EB84 File Offset: 0x0000DF84
		internal static string VertexElementOutsideStride
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexElementOutsideStride", Resources.resourceCulture);
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000EBA8 File Offset: 0x0000DFA8
		internal static string VertexElementsOverlap
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexElementsOverlap", Resources.resourceCulture);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000EBCC File Offset: 0x0000DFCC
		internal static string VertexHasUnknownBoneName
		{
			get
			{
				return Resources.ResourceManager.GetString("VertexHasUnknownBoneName", Resources.resourceCulture);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000EBF0 File Offset: 0x0000DFF0
		internal static string VideoInvalidContent
		{
			get
			{
				return Resources.ResourceManager.GetString("VideoInvalidContent", Resources.resourceCulture);
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000EC14 File Offset: 0x0000E014
		internal static string VideoProcessorDisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString("VideoProcessorDisplayName", Resources.resourceCulture);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000EC38 File Offset: 0x0000E038
		internal static string VideoProcessorParameterSoundTrackType
		{
			get
			{
				return Resources.ResourceManager.GetString("VideoProcessorParameterSoundTrackType", Resources.resourceCulture);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000EC5C File Offset: 0x0000E05C
		internal static string VideoProcessorParameterSoundTrackTypeDescription
		{
			get
			{
				return Resources.ResourceManager.GetString("VideoProcessorParameterSoundTrackTypeDescription", Resources.resourceCulture);
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000EC80 File Offset: 0x0000E080
		internal static string WarnDuplicateAsset
		{
			get
			{
				return Resources.ResourceManager.GetString("WarnDuplicateAsset", Resources.resourceCulture);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000ECA4 File Offset: 0x0000E0A4
		internal static string WarnDuplicateAssetBuiltUsing
		{
			get
			{
				return Resources.ResourceManager.GetString("WarnDuplicateAssetBuiltUsing", Resources.resourceCulture);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000ECC8 File Offset: 0x0000E0C8
		internal static string WarnDuplicateAssetNoProcessor
		{
			get
			{
				return Resources.ResourceManager.GetString("WarnDuplicateAssetNoProcessor", Resources.resourceCulture);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000ECEC File Offset: 0x0000E0EC
		internal static string WarnDuplicateAssetReferencedBy
		{
			get
			{
				return Resources.ResourceManager.GetString("WarnDuplicateAssetReferencedBy", Resources.resourceCulture);
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000ED10 File Offset: 0x0000E110
		internal static string WriteExternalReferenceBadPath
		{
			get
			{
				return Resources.ResourceManager.GetString("WriteExternalReferenceBadPath", Resources.resourceCulture);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000ED34 File Offset: 0x0000E134
		internal static string WriteExternalReferenceNotXnb
		{
			get
			{
				return Resources.ResourceManager.GetString("WriteExternalReferenceNotXnb", Resources.resourceCulture);
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000ED58 File Offset: 0x0000E158
		internal static string WrongArgumentType
		{
			get
			{
				return Resources.ResourceManager.GetString("WrongArgumentType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000ED7C File Offset: 0x0000E17C
		internal static string WrongContentProcessorInputType
		{
			get
			{
				return Resources.ResourceManager.GetString("WrongContentProcessorInputType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000EDA0 File Offset: 0x0000E1A0
		internal static string WrongContentProcessorOutputType
		{
			get
			{
				return Resources.ResourceManager.GetString("WrongContentProcessorOutputType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000EDC4 File Offset: 0x0000E1C4
		internal static string WrongExternalReferenceType
		{
			get
			{
				return Resources.ResourceManager.GetString("WrongExternalReferenceType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000EDE8 File Offset: 0x0000E1E8
		internal static string WrongSharedResourceType
		{
			get
			{
				return Resources.ResourceManager.GetString("WrongSharedResourceType", Resources.resourceCulture);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000EE0C File Offset: 0x0000E20C
		internal static string WrongVertexChannelSize
		{
			get
			{
				return Resources.ResourceManager.GetString("WrongVertexChannelSize", Resources.resourceCulture);
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000EE30 File Offset: 0x0000E230
		internal static string WrongXmlType
		{
			get
			{
				return Resources.ResourceManager.GetString("WrongXmlType", Resources.resourceCulture);
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000EE54 File Offset: 0x0000E254
		internal static string XactBuildFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("XactBuildFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000EE78 File Offset: 0x0000E278
		internal static string XactBuilding
		{
			get
			{
				return Resources.ResourceManager.GetString("XactBuilding", Resources.resourceCulture);
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000EE9C File Offset: 0x0000E29C
		internal static string XactMissingWaveFile
		{
			get
			{
				return Resources.ResourceManager.GetString("XactMissingWaveFile", Resources.resourceCulture);
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000EEC0 File Offset: 0x0000E2C0
		internal static string XactProcessing
		{
			get
			{
				return Resources.ResourceManager.GetString("XactProcessing", Resources.resourceCulture);
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000EEE4 File Offset: 0x0000E2E4
		internal static string XactProjectFileNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("XactProjectFileNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000EF08 File Offset: 0x0000E308
		internal static string XactSerializing
		{
			get
			{
				return Resources.ResourceManager.GetString("XactSerializing", Resources.resourceCulture);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000EF2C File Offset: 0x0000E32C
		internal static string XactSkipBuild
		{
			get
			{
				return Resources.ResourceManager.GetString("XactSkipBuild", Resources.resourceCulture);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000EF50 File Offset: 0x0000E350
		internal static string XactWrongVersion
		{
			get
			{
				return Resources.ResourceManager.GetString("XactWrongVersion", Resources.resourceCulture);
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000EF74 File Offset: 0x0000E374
		internal static string XmDeserializelException
		{
			get
			{
				return Resources.ResourceManager.GetString("XmDeserializelException", Resources.resourceCulture);
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0000EF98 File Offset: 0x0000E398
		internal static string XmlImporterDisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString("XmlImporterDisplayName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000EFBC File Offset: 0x0000E3BC
		internal static string ZeroSizeIndexBuffer
		{
			get
			{
				return Resources.ResourceManager.GetString("ZeroSizeIndexBuffer", Resources.resourceCulture);
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000EFE0 File Offset: 0x0000E3E0
		internal static string ZeroSizeVertexBuffer
		{
			get
			{
				return Resources.ResourceManager.GetString("ZeroSizeVertexBuffer", Resources.resourceCulture);
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000F004 File Offset: 0x0000E404
		internal static string ZeroSizeVertexDeclaration
		{
			get
			{
				return Resources.ResourceManager.GetString("ZeroSizeVertexDeclaration", Resources.resourceCulture);
			}
		}

		// Token: 0x04000131 RID: 305
		private static ResourceManager resourceMan;

		// Token: 0x04000132 RID: 306
		private static CultureInfo resourceCulture;
	}
}
