using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;
using Newtonsoft.Json.Linq;
using Terraria.Social;
using Terraria.Testing;
using Terraria.UI;
using Terraria.Utilities;

namespace Terraria.Achievements
{
	// Token: 0x02000B3A RID: 2874
	public class AchievementManager
	{
		// Token: 0x1400005F RID: 95
		// (add) Token: 0x0600533C RID: 21308 RVA: 0x006FF778 File Offset: 0x006FD978
		// (remove) Token: 0x0600533D RID: 21309 RVA: 0x006FF7B0 File Offset: 0x006FD9B0
		public event Achievement.AchievementCompleted OnAchievementCompleted;

		// Token: 0x0600533E RID: 21310 RVA: 0x006FF7E8 File Offset: 0x006FD9E8
		public AchievementManager()
		{
			if (SocialAPI.Achievements != null)
			{
				this._savePath = SocialAPI.Achievements.GetSavePath();
				this._isCloudSave = true;
				this._cryptoKey = SocialAPI.Achievements.GetEncryptionKey();
				return;
			}
			this._savePath = Main.SavePath + Path.DirectorySeparatorChar.ToString() + "achievements.dat";
			this._isCloudSave = false;
			this._cryptoKey = Encoding.ASCII.GetBytes("RELOGIC-TERRARIA");
		}

		// Token: 0x0600533F RID: 21311 RVA: 0x006FF889 File Offset: 0x006FDA89
		public void Save()
		{
			FileUtilities.ProtectedInvoke(delegate
			{
				this.Save(this._savePath, this._isCloudSave);
			});
		}

		// Token: 0x06005340 RID: 21312 RVA: 0x006FF89C File Offset: 0x006FDA9C
		private void Save(string path, bool cloud)
		{
			object ioLock = AchievementManager._ioLock;
			lock (ioLock)
			{
				if (SocialAPI.Achievements != null)
				{
					SocialAPI.Achievements.StoreStats();
				}
				try
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, new RijndaelManaged().CreateEncryptor(this._cryptoKey, this._cryptoKey), CryptoStreamMode.Write))
						{
							using (BsonWriter bsonWriter = new BsonWriter(cryptoStream))
							{
								JsonSerializer.Create(this._serializerSettings).Serialize(bsonWriter, this._achievements);
								bsonWriter.Flush();
								cryptoStream.FlushFinalBlock();
								FileUtilities.WriteAllBytes(path, memoryStream.ToArray(), cloud);
							}
						}
					}
				}
				catch (Exception exception)
				{
					FancyErrorPrinter.ShowFileSavingFailError(exception, this._savePath);
				}
			}
		}

		// Token: 0x06005341 RID: 21313 RVA: 0x006FF9AC File Offset: 0x006FDBAC
		public List<Achievement> CreateAchievementsList()
		{
			return this._achievements.Values.ToList<Achievement>();
		}

		// Token: 0x06005342 RID: 21314 RVA: 0x006FF9BE File Offset: 0x006FDBBE
		public void Load()
		{
			this.Load(this._savePath, this._isCloudSave);
		}

		// Token: 0x06005343 RID: 21315 RVA: 0x006FF9D4 File Offset: 0x006FDBD4
		private void Load(string path, bool cloud)
		{
			bool flag = false;
			object ioLock = AchievementManager._ioLock;
			lock (ioLock)
			{
				if (!FileUtilities.Exists(path, cloud))
				{
					return;
				}
				byte[] buffer = FileUtilities.ReadAllBytes(path, cloud);
				Dictionary<string, AchievementManager.StoredAchievement> dictionary = null;
				try
				{
					using (MemoryStream memoryStream = new MemoryStream(buffer))
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, new RijndaelManaged().CreateDecryptor(this._cryptoKey, this._cryptoKey), CryptoStreamMode.Read))
						{
							using (BsonReader bsonReader = new BsonReader(cryptoStream))
							{
								dictionary = JsonSerializer.Create(this._serializerSettings).Deserialize<Dictionary<string, AchievementManager.StoredAchievement>>(bsonReader);
							}
						}
					}
				}
				catch (Exception)
				{
					FileUtilities.Delete(path, cloud, false);
					return;
				}
				if (dictionary == null)
				{
					return;
				}
				foreach (KeyValuePair<string, AchievementManager.StoredAchievement> keyValuePair in dictionary)
				{
					if (this._achievements.ContainsKey(keyValuePair.Key))
					{
						this._achievements[keyValuePair.Key].Load(keyValuePair.Value.Conditions);
					}
				}
				if (SocialAPI.Achievements != null)
				{
					foreach (KeyValuePair<string, Achievement> keyValuePair2 in this._achievements)
					{
						if (keyValuePair2.Value.IsCompleted && !SocialAPI.Achievements.IsAchievementCompleted(keyValuePair2.Key))
						{
							flag = true;
							keyValuePair2.Value.ClearProgress();
						}
					}
				}
			}
			if (flag)
			{
				this.Save();
			}
		}

		// Token: 0x06005344 RID: 21316 RVA: 0x006FFC20 File Offset: 0x006FDE20
		public bool Clear(string achievementName)
		{
			if (SocialAPI.Achievements != null)
			{
				return false;
			}
			Achievement achievement;
			if (!this._achievements.TryGetValue(achievementName, out achievement))
			{
				return false;
			}
			achievement.ClearProgress();
			this.Save();
			return true;
		}

		// Token: 0x06005345 RID: 21317 RVA: 0x006FFC58 File Offset: 0x006FDE58
		public void ClearAll()
		{
			if (SocialAPI.Achievements != null)
			{
				return;
			}
			foreach (KeyValuePair<string, Achievement> keyValuePair in this._achievements)
			{
				keyValuePair.Value.ClearProgress();
			}
			this.Save();
		}

		// Token: 0x06005346 RID: 21318 RVA: 0x006FFCC0 File Offset: 0x006FDEC0
		private void AchievementCompleted(Achievement achievement)
		{
			this.Save();
			if (this.OnAchievementCompleted != null)
			{
				this.OnAchievementCompleted(achievement);
			}
		}

		// Token: 0x06005347 RID: 21319 RVA: 0x006FFCDC File Offset: 0x006FDEDC
		public void Register(Achievement achievement)
		{
			this._achievements.Add(achievement.Name, achievement);
			achievement.OnCompleted += this.AchievementCompleted;
		}

		// Token: 0x06005348 RID: 21320 RVA: 0x006FFD02 File Offset: 0x006FDF02
		public void RegisterIconIndex(string achievementName, int iconIndex)
		{
			this._achievementIconIndexes.Add(achievementName, iconIndex);
		}

		// Token: 0x06005349 RID: 21321 RVA: 0x006FFD11 File Offset: 0x006FDF11
		public void RegisterAchievementCategory(string achievementName, AchievementCategory category)
		{
			Invariant.Assert(this._achievements.ContainsKey(achievementName), "RegisterAchievementCategory was called on an achievement that doesn't exist.");
			this._achievements[achievementName].SetCategory(category);
		}

		// Token: 0x0600534A RID: 21322 RVA: 0x006FFD3C File Offset: 0x006FDF3C
		public Achievement GetAchievement(string achievementName)
		{
			Achievement result;
			if (this._achievements.TryGetValue(achievementName, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x0600534B RID: 21323 RVA: 0x006FFD5C File Offset: 0x006FDF5C
		public T GetCondition<T>(string achievementName, string conditionName) where T : AchievementCondition
		{
			return this.GetCondition(achievementName, conditionName) as T;
		}

		// Token: 0x0600534C RID: 21324 RVA: 0x006FFD70 File Offset: 0x006FDF70
		public AchievementCondition GetCondition(string achievementName, string conditionName)
		{
			Achievement achievement;
			if (this._achievements.TryGetValue(achievementName, out achievement))
			{
				return achievement.GetCondition(conditionName);
			}
			return null;
		}

		// Token: 0x0600534D RID: 21325 RVA: 0x006FFD98 File Offset: 0x006FDF98
		public int GetIconIndex(string achievementName)
		{
			int result;
			if (this._achievementIconIndexes.TryGetValue(achievementName, out result))
			{
				return result;
			}
			return 0;
		}

		// Token: 0x04007990 RID: 31120
		private string _savePath;

		// Token: 0x04007991 RID: 31121
		private bool _isCloudSave;

		// Token: 0x04007993 RID: 31123
		private Dictionary<string, Achievement> _achievements = new Dictionary<string, Achievement>();

		// Token: 0x04007994 RID: 31124
		private readonly JsonSerializerSettings _serializerSettings = new JsonSerializerSettings();

		// Token: 0x04007995 RID: 31125
		private byte[] _cryptoKey;

		// Token: 0x04007996 RID: 31126
		private Dictionary<string, int> _achievementIconIndexes = new Dictionary<string, int>();

		// Token: 0x04007997 RID: 31127
		private static object _ioLock = new object();

		// Token: 0x02000B3B RID: 2875
		private class StoredAchievement
		{
			// Token: 0x04007998 RID: 31128
			[JsonProperty]
			public Dictionary<string, JObject> Conditions;
		}
	}
}
