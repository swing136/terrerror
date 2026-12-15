using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Terraria.Social.Base
{
	// Token: 0x02000308 RID: 776
	public abstract class AWorkshopEntry
	{
		// Token: 0x06002434 RID: 9268 RVA: 0x005345B0 File Offset: 0x005327B0
		public static string ReadHeader(string jsonText)
		{
			JToken jtoken;
			if (!JObject.Parse(jsonText).TryGetValue("ContentType", ref jtoken))
			{
				return null;
			}
			return jtoken.ToObject<string>();
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x005345DC File Offset: 0x005327DC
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

		// Token: 0x06002436 RID: 9270 RVA: 0x00534658 File Offset: 0x00532858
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

		// Token: 0x06002437 RID: 9271 RVA: 0x00534708 File Offset: 0x00532908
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

		// Token: 0x04001D89 RID: 7561
		public const int CurrentWorkshopPublishVersion = 1;

		// Token: 0x04001D8A RID: 7562
		public const string ContentTypeName_World = "World";

		// Token: 0x04001D8B RID: 7563
		public const string ContentTypeName_ResourcePack = "ResourcePack";

		// Token: 0x04001D8C RID: 7564
		protected const string HeaderFileName = "Workshop.json";

		// Token: 0x04001D8D RID: 7565
		protected const string ContentTypeJsonCategoryField = "ContentType";

		// Token: 0x04001D8E RID: 7566
		protected const string WorkshopPublishedVersionField = "WorkshopPublishedVersion";

		// Token: 0x04001D8F RID: 7567
		protected const string WorkshopEntryField = "SteamEntryId";

		// Token: 0x04001D90 RID: 7568
		protected const string TagsField = "Tags";

		// Token: 0x04001D91 RID: 7569
		protected const string PreviewImageField = "PreviewImagePath";

		// Token: 0x04001D92 RID: 7570
		protected const string PublictyField = "Publicity";

		// Token: 0x04001D93 RID: 7571
		protected static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = 0,
			MetadataPropertyHandling = 1,
			Formatting = 1
		};
	}
}
