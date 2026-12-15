using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Terraria.Social.Base
{
	// Token: 0x02000364 RID: 868
	public abstract class AWorkshopEntry
	{
		// Token: 0x0600280F RID: 10255 RVA: 0x0055C0AC File Offset: 0x0055A2AC
		public static string ReadHeader(string jsonText)
		{
			JToken jtoken;
			if (!JObject.Parse(jsonText).TryGetValue("ContentType", ref jtoken))
			{
				return null;
			}
			return jtoken.ToObject<string>();
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x0055C0D8 File Offset: 0x0055A2D8
		protected static string CreateHeaderJson(string contentTypeName, ulong workshopEntryId, string[] tags, WorkshopItemPublicSettingId publicity, string previewImagePath)
		{
			new JObject();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["WorkshopPublishedVersion"] = 1;
			dictionary["ContentType"] = contentTypeName;
			dictionary["SteamEntryId"] = workshopEntryId;
			if (tags != null && tags.Length != 0)
			{
				dictionary["Tags"] = JArray.FromObject(tags);
			}
			dictionary["Publicity"] = publicity;
			return JsonConvert.SerializeObject(dictionary, AWorkshopEntry.SerializerSettings);
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x0055C154 File Offset: 0x0055A354
		public static bool TryReadingManifest(string filePath, out FoundWorkshopEntryInfo info)
		{
			info = null;
			if (!File.Exists(filePath))
			{
				return false;
			}
			string text = File.ReadAllText(filePath);
			info = new FoundWorkshopEntryInfo();
			Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(text, AWorkshopEntry.SerializerSettings);
			if (dictionary == null)
			{
				return false;
			}
			if (!AWorkshopEntry.TryGet<ulong>(dictionary, "SteamEntryId", out info.workshopEntryId))
			{
				return false;
			}
			int publishedVersion;
			if (!AWorkshopEntry.TryGet<int>(dictionary, "WorkshopPublishedVersion", out publishedVersion))
			{
				publishedVersion = 1;
			}
			info.publishedVersion = publishedVersion;
			JArray jarray;
			if (AWorkshopEntry.TryGet<JArray>(dictionary, "Tags", out jarray))
			{
				info.tags = jarray.ToObject<string[]>();
			}
			int publicity;
			if (AWorkshopEntry.TryGet<int>(dictionary, "Publicity", out publicity))
			{
				info.publicity = (WorkshopItemPublicSettingId)publicity;
			}
			AWorkshopEntry.TryGet<string>(dictionary, "PreviewImagePath", out info.previewImagePath);
			return true;
		}

		// Token: 0x06002812 RID: 10258 RVA: 0x0055C204 File Offset: 0x0055A404
		protected static bool TryGet<T>(Dictionary<string, object> dict, string name, out T outputValue)
		{
			outputValue = default(T);
			bool result;
			try
			{
				object obj;
				if (dict.TryGetValue(name, out obj))
				{
					if (obj is T)
					{
						outputValue = (T)((object)obj);
						result = true;
					}
					else if (obj is JObject)
					{
						outputValue = JsonConvert.DeserializeObject<T>(((JObject)obj).ToString());
						result = true;
					}
					else
					{
						outputValue = (T)((object)Convert.ChangeType(obj, typeof(T)));
						result = true;
					}
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0400200F RID: 8207
		public const int CurrentWorkshopPublishVersion = 1;

		// Token: 0x04002010 RID: 8208
		public const string ContentTypeName_World = "World";

		// Token: 0x04002011 RID: 8209
		public const string ContentTypeName_ResourcePack = "ResourcePack";

		// Token: 0x04002012 RID: 8210
		protected const string HeaderFileName = "Workshop.json";

		// Token: 0x04002013 RID: 8211
		protected const string ContentTypeJsonCategoryField = "ContentType";

		// Token: 0x04002014 RID: 8212
		protected const string WorkshopPublishedVersionField = "WorkshopPublishedVersion";

		// Token: 0x04002015 RID: 8213
		protected const string WorkshopEntryField = "SteamEntryId";

		// Token: 0x04002016 RID: 8214
		protected const string TagsField = "Tags";

		// Token: 0x04002017 RID: 8215
		protected const string PreviewImageField = "PreviewImagePath";

		// Token: 0x04002018 RID: 8216
		protected const string PublictyField = "Publicity";

		// Token: 0x04002019 RID: 8217
		protected static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = 0,
			MetadataPropertyHandling = 1,
			Formatting = 1
		};
	}
}
