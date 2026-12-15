using System;
using System.Collections.Generic;
using System.IO;
using Steamworks;
using Terraria.IO;
using Terraria.Social.Base;
using Terraria.Utilities;

namespace Terraria.Social.Steam
{
	// Token: 0x02000338 RID: 824
	public class WorkshopHelper
	{
		// Token: 0x02000339 RID: 825
		public class UGCBased
		{
			// Token: 0x04001F81 RID: 8065
			public const string ManifestFileName = "workshop.json";

			// Token: 0x0200033A RID: 826
			public struct SteamWorkshopItem
			{
				// Token: 0x04001F82 RID: 8066
				public string ContentFolderPath;

				// Token: 0x04001F83 RID: 8067
				public string Description;

				// Token: 0x04001F84 RID: 8068
				public string PreviewImagePath;

				// Token: 0x04001F85 RID: 8069
				public string[] Tags;

				// Token: 0x04001F86 RID: 8070
				public string Title;

				// Token: 0x04001F87 RID: 8071
				public ERemoteStoragePublishedFileVisibility? Visibility;
			}

			// Token: 0x0200033B RID: 827
			public class Downloader
			{
				// Token: 0x1700036F RID: 879
				// (get) Token: 0x06002714 RID: 10004 RVA: 0x00558C23 File Offset: 0x00556E23
				// (set) Token: 0x06002715 RID: 10005 RVA: 0x00558C2B File Offset: 0x00556E2B
				public List<string> ResourcePackPaths { get; private set; }

				// Token: 0x17000370 RID: 880
				// (get) Token: 0x06002716 RID: 10006 RVA: 0x00558C34 File Offset: 0x00556E34
				// (set) Token: 0x06002717 RID: 10007 RVA: 0x00558C3C File Offset: 0x00556E3C
				public List<string> WorldPaths { get; private set; }

				// Token: 0x06002718 RID: 10008 RVA: 0x00558C45 File Offset: 0x00556E45
				public Downloader()
				{
					this.ResourcePackPaths = new List<string>();
					this.WorldPaths = new List<string>();
				}

				// Token: 0x06002719 RID: 10009 RVA: 0x00558C63 File Offset: 0x00556E63
				public static WorkshopHelper.UGCBased.Downloader Create()
				{
					return new WorkshopHelper.UGCBased.Downloader();
				}

				// Token: 0x0600271A RID: 10010 RVA: 0x00558C6C File Offset: 0x00556E6C
				public List<string> GetListOfSubscribedItemsPaths()
				{
					PublishedFileId_t[] array = new PublishedFileId_t[SteamUGC.GetNumSubscribedItems()];
					SteamUGC.GetSubscribedItems(array, (uint)array.Length);
					ulong num = 0UL;
					string empty = string.Empty;
					uint num2 = 0U;
					List<string> list = new List<string>();
					PublishedFileId_t[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						if (SteamUGC.GetItemInstallInfo(array2[i], ref num, ref empty, 1024U, ref num2))
						{
							list.Add(empty);
						}
					}
					return list;
				}

				// Token: 0x0600271B RID: 10011 RVA: 0x00558CD6 File Offset: 0x00556ED6
				public bool Prepare(WorkshopIssueReporter issueReporter)
				{
					return this.Refresh(issueReporter);
				}

				// Token: 0x0600271C RID: 10012 RVA: 0x00558CE0 File Offset: 0x00556EE0
				public bool Refresh(WorkshopIssueReporter issueReporter)
				{
					this.ResourcePackPaths.Clear();
					this.WorldPaths.Clear();
					foreach (string text in this.GetListOfSubscribedItemsPaths())
					{
						if (text != null)
						{
							try
							{
								string path = text + Path.DirectorySeparatorChar.ToString() + "workshop.json";
								if (File.Exists(path))
								{
									string a = AWorkshopEntry.ReadHeader(File.ReadAllText(path));
									if (!(a == "World"))
									{
										if (a == "ResourcePack")
										{
											this.ResourcePackPaths.Add(text);
										}
									}
									else
									{
										this.WorldPaths.Add(text);
									}
								}
							}
							catch (Exception exception)
							{
								issueReporter.ReportDownloadProblem("Workshop.ReportIssue_FailedToLoadSubscribedFile", text, exception);
								return false;
							}
						}
					}
					return true;
				}
			}

			// Token: 0x0200033C RID: 828
			public class PublishedItemsFinder
			{
				// Token: 0x0600271D RID: 10013 RVA: 0x00558DDC File Offset: 0x00556FDC
				public bool HasItemOfId(ulong id)
				{
					return this._items.ContainsKey(id);
				}

				// Token: 0x0600271E RID: 10014 RVA: 0x00558DEA File Offset: 0x00556FEA
				public static WorkshopHelper.UGCBased.PublishedItemsFinder Create()
				{
					WorkshopHelper.UGCBased.PublishedItemsFinder publishedItemsFinder = new WorkshopHelper.UGCBased.PublishedItemsFinder();
					publishedItemsFinder.LoadHooks();
					return publishedItemsFinder;
				}

				// Token: 0x0600271F RID: 10015 RVA: 0x00558DF7 File Offset: 0x00556FF7
				private void LoadHooks()
				{
					this.OnSteamUGCQueryCompletedCallResult = CallResult<SteamUGCQueryCompleted_t>.Create(new CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate(this.OnSteamUGCQueryCompleted));
					this.OnSteamUGCRequestUGCDetailsResultCallResult = CallResult<SteamUGCRequestUGCDetailsResult_t>.Create(new CallResult<SteamUGCRequestUGCDetailsResult_t>.APIDispatchDelegate(this.OnSteamUGCRequestUGCDetailsResult));
				}

				// Token: 0x06002720 RID: 10016 RVA: 0x00558E27 File Offset: 0x00557027
				public void Prepare()
				{
					this.Refresh();
				}

				// Token: 0x06002721 RID: 10017 RVA: 0x00558E30 File Offset: 0x00557030
				public void Refresh()
				{
					this.m_UGCQueryHandle = SteamUGC.CreateQueryUserUGCRequest(SteamUser.GetSteamID().GetAccountID(), 0, -1, 0, SteamUtils.GetAppID(), SteamUtils.GetAppID(), 1U);
					SteamAPICall_t steamAPICall_t = SteamUGC.SendQueryUGCRequest(this.m_UGCQueryHandle);
					this.OnSteamUGCQueryCompletedCallResult.Set(steamAPICall_t, new CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate(this.OnSteamUGCQueryCompleted));
				}

				// Token: 0x06002722 RID: 10018 RVA: 0x00558E88 File Offset: 0x00557088
				private void OnSteamUGCQueryCompleted(SteamUGCQueryCompleted_t pCallback, bool bIOFailure)
				{
					this._items.Clear();
					if (bIOFailure || pCallback.m_eResult != 1)
					{
						SteamUGC.ReleaseQueryUGCRequest(this.m_UGCQueryHandle);
						return;
					}
					for (uint num = 0U; num < pCallback.m_unNumResultsReturned; num += 1U)
					{
						SteamUGCDetails_t steamUGCDetails_t;
						SteamUGC.GetQueryUGCResult(this.m_UGCQueryHandle, num, ref steamUGCDetails_t);
						ulong publishedFileId = steamUGCDetails_t.m_nPublishedFileId.m_PublishedFileId;
						WorkshopHelper.UGCBased.SteamWorkshopItem value = new WorkshopHelper.UGCBased.SteamWorkshopItem
						{
							Title = steamUGCDetails_t.m_rgchTitle,
							Description = steamUGCDetails_t.m_rgchDescription
						};
						this._items.Add(publishedFileId, value);
					}
					SteamUGC.ReleaseQueryUGCRequest(this.m_UGCQueryHandle);
				}

				// Token: 0x06002723 RID: 10019 RVA: 0x0000B7AA File Offset: 0x000099AA
				private void OnSteamUGCRequestUGCDetailsResult(SteamUGCRequestUGCDetailsResult_t pCallback, bool bIOFailure)
				{
				}

				// Token: 0x04001F8A RID: 8074
				private Dictionary<ulong, WorkshopHelper.UGCBased.SteamWorkshopItem> _items = new Dictionary<ulong, WorkshopHelper.UGCBased.SteamWorkshopItem>();

				// Token: 0x04001F8B RID: 8075
				private UGCQueryHandle_t m_UGCQueryHandle;

				// Token: 0x04001F8C RID: 8076
				private CallResult<SteamUGCQueryCompleted_t> OnSteamUGCQueryCompletedCallResult;

				// Token: 0x04001F8D RID: 8077
				private CallResult<SteamUGCRequestUGCDetailsResult_t> OnSteamUGCRequestUGCDetailsResultCallResult;
			}

			// Token: 0x0200033D RID: 829
			public abstract class APublisherInstance
			{
				// Token: 0x06002725 RID: 10021 RVA: 0x00558F40 File Offset: 0x00557140
				public void PublishContent(WorkshopHelper.UGCBased.PublishedItemsFinder finder, WorkshopIssueReporter issueReporter, WorkshopHelper.UGCBased.APublisherInstance.FinishedPublishingAction endAction, string itemTitle, string itemDescription, string contentFolderPath, string previewImagePath, WorkshopItemPublicSettingId publicity, string[] tags)
				{
					this._issueReporter = issueReporter;
					this._endAction = endAction;
					this._createItemHook = CallResult<CreateItemResult_t>.Create(new CallResult<CreateItemResult_t>.APIDispatchDelegate(this.CreateItemResult));
					this._updateItemHook = CallResult<SubmitItemUpdateResult_t>.Create(new CallResult<SubmitItemUpdateResult_t>.APIDispatchDelegate(this.UpdateItemResult));
					ERemoteStoragePublishedFileVisibility visibility = this.GetVisibility(publicity);
					this._entryData = new WorkshopHelper.UGCBased.SteamWorkshopItem
					{
						Title = itemTitle,
						Description = itemDescription,
						ContentFolderPath = contentFolderPath,
						Tags = tags,
						PreviewImagePath = previewImagePath,
						Visibility = new ERemoteStoragePublishedFileVisibility?(visibility)
					};
					ulong? num = null;
					FoundWorkshopEntryInfo foundWorkshopEntryInfo;
					if (AWorkshopEntry.TryReadingManifest(contentFolderPath + Path.DirectorySeparatorChar.ToString() + "workshop.json", out foundWorkshopEntryInfo))
					{
						num = new ulong?(foundWorkshopEntryInfo.workshopEntryId);
					}
					if (num != null && finder.HasItemOfId(num.Value))
					{
						this._publishedFileID = new PublishedFileId_t(num.Value);
						this.PreventUpdatingCertainThings();
						this.UpdateItem();
						return;
					}
					this.CreateItem();
				}

				// Token: 0x06002726 RID: 10022 RVA: 0x00559053 File Offset: 0x00557253
				private void PreventUpdatingCertainThings()
				{
					this._entryData.Title = null;
					this._entryData.Description = null;
				}

				// Token: 0x06002727 RID: 10023 RVA: 0x0055906D File Offset: 0x0055726D
				private ERemoteStoragePublishedFileVisibility GetVisibility(WorkshopItemPublicSettingId publicityId)
				{
					switch (publicityId)
					{
					default:
						return 2;
					case WorkshopItemPublicSettingId.FriendsOnly:
						return 1;
					case WorkshopItemPublicSettingId.Public:
						return 0;
					}
				}

				// Token: 0x06002728 RID: 10024 RVA: 0x00559088 File Offset: 0x00557288
				private void CreateItem()
				{
					SteamAPICall_t steamAPICall_t = SteamUGC.CreateItem(SteamUtils.GetAppID(), 0);
					this._createItemHook.Set(steamAPICall_t, new CallResult<CreateItemResult_t>.APIDispatchDelegate(this.CreateItemResult));
				}

				// Token: 0x06002729 RID: 10025 RVA: 0x005590BC File Offset: 0x005572BC
				private void CreateItemResult(CreateItemResult_t param, bool bIOFailure)
				{
					if (bIOFailure)
					{
						param.m_eResult = 37;
					}
					if (param.m_eResult != 1)
					{
						this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_WithoutKnownReason", new
						{
							Reason = param.m_eResult.ToString()
						});
						this._endAction(this);
						return;
					}
					this._publishedFileID = param.m_nPublishedFileId;
					if (!this.TryWritingManifestToFolder(this._entryData.ContentFolderPath, this.GetHeaderText()))
					{
						this._endAction(this);
						return;
					}
					if (param.m_bUserNeedsToAcceptWorkshopLegalAgreement)
					{
						this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_UserDidNotAcceptWorkshopTermsOfService");
						this._endAction(this);
						return;
					}
					this.UpdateItem();
				}

				// Token: 0x0600272A RID: 10026
				protected abstract string GetHeaderText();

				// Token: 0x0600272B RID: 10027
				protected abstract void PrepareContentForUpdate();

				// Token: 0x0600272C RID: 10028 RVA: 0x00559170 File Offset: 0x00557370
				private void UpdateItem()
				{
					if (!this.TryWritingManifestToFolder(this._entryData.ContentFolderPath, this.GetHeaderText()))
					{
						this._endAction(this);
						return;
					}
					this.PrepareContentForUpdate();
					UGCUpdateHandle_t ugcupdateHandle_t = SteamUGC.StartItemUpdate(SteamUtils.GetAppID(), this._publishedFileID);
					if (this._entryData.Title != null)
					{
						SteamUGC.SetItemTitle(ugcupdateHandle_t, this._entryData.Title);
					}
					if (this._entryData.Description != null)
					{
						SteamUGC.SetItemDescription(ugcupdateHandle_t, this._entryData.Description);
					}
					SteamUGC.SetItemContent(ugcupdateHandle_t, this._entryData.ContentFolderPath);
					SteamUGC.SetItemTags(ugcupdateHandle_t, this._entryData.Tags, false);
					if (this._entryData.PreviewImagePath != null)
					{
						SteamUGC.SetItemPreview(ugcupdateHandle_t, this._entryData.PreviewImagePath);
					}
					if (this._entryData.Visibility != null)
					{
						SteamUGC.SetItemVisibility(ugcupdateHandle_t, this._entryData.Visibility.Value);
					}
					SteamAPICall_t steamAPICall_t = SteamUGC.SubmitItemUpdate(ugcupdateHandle_t, "");
					this._updateHandle = ugcupdateHandle_t;
					this._updateItemHook.Set(steamAPICall_t, new CallResult<SubmitItemUpdateResult_t>.APIDispatchDelegate(this.UpdateItemResult));
				}

				// Token: 0x0600272D RID: 10029 RVA: 0x00559290 File Offset: 0x00557490
				private void UpdateItemResult(SubmitItemUpdateResult_t param, bool bIOFailure)
				{
					if (bIOFailure)
					{
						param.m_eResult = 37;
					}
					EResult eResult = param.m_eResult;
					if (eResult <= 9)
					{
						if (eResult == 1)
						{
							if (param.m_bUserNeedsToAcceptWorkshopLegalAgreement)
							{
								this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_UserDidNotAcceptWorkshopTermsOfService");
							}
							SteamFriends.ActivateGameOverlayToWebPage("steam://url/CommunityFilePage/" + this._publishedFileID.m_PublishedFileId, 0);
							goto IL_102;
						}
						if (eResult == 8)
						{
							this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_InvalidParametersForPublishing");
							goto IL_102;
						}
						if (eResult == 9)
						{
							this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_CouldNotFindFolderToUpload");
							goto IL_102;
						}
					}
					else
					{
						if (eResult == 15)
						{
							this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_AccessDeniedBecauseUserDoesntOwnLicenseForApp");
							goto IL_102;
						}
						if (eResult == 25)
						{
							this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_LimitExceeded");
							goto IL_102;
						}
						if (eResult == 33)
						{
							this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_SteamFileLockFailed");
							goto IL_102;
						}
					}
					this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_WithoutKnownReason", new
					{
						Reason = param.m_eResult.ToString()
					});
					IL_102:
					this._endAction(this);
				}

				// Token: 0x0600272E RID: 10030 RVA: 0x005593AC File Offset: 0x005575AC
				private bool TryWritingManifestToFolder(string folderPath, string manifestText)
				{
					string path = folderPath + Path.DirectorySeparatorChar.ToString() + "workshop.json";
					bool result = true;
					try
					{
						File.WriteAllText(path, manifestText);
					}
					catch (Exception exception)
					{
						this._issueReporter.ReportManifestCreationProblem("Workshop.ReportIssue_CouldNotCreateResourcePackManifestFile", exception);
						result = false;
					}
					return result;
				}

				// Token: 0x0600272F RID: 10031 RVA: 0x00559404 File Offset: 0x00557604
				public bool TryGetProgress(out float progress)
				{
					progress = 0f;
					if (this._updateHandle == default(UGCUpdateHandle_t))
					{
						return false;
					}
					ulong num;
					ulong num2;
					SteamUGC.GetItemUpdateProgress(this._updateHandle, ref num, ref num2);
					if (num2 == 0UL)
					{
						return false;
					}
					progress = (float)(num / num2);
					return true;
				}

				// Token: 0x04001F8E RID: 8078
				protected WorkshopItemPublicSettingId _publicity;

				// Token: 0x04001F8F RID: 8079
				protected WorkshopHelper.UGCBased.SteamWorkshopItem _entryData;

				// Token: 0x04001F90 RID: 8080
				protected PublishedFileId_t _publishedFileID;

				// Token: 0x04001F91 RID: 8081
				private UGCUpdateHandle_t _updateHandle;

				// Token: 0x04001F92 RID: 8082
				private CallResult<CreateItemResult_t> _createItemHook;

				// Token: 0x04001F93 RID: 8083
				private CallResult<SubmitItemUpdateResult_t> _updateItemHook;

				// Token: 0x04001F94 RID: 8084
				private WorkshopHelper.UGCBased.APublisherInstance.FinishedPublishingAction _endAction;

				// Token: 0x04001F95 RID: 8085
				private WorkshopIssueReporter _issueReporter;

				// Token: 0x0200033E RID: 830
				// (Invoke) Token: 0x06002732 RID: 10034
				public delegate void FinishedPublishingAction(WorkshopHelper.UGCBased.APublisherInstance instance);
			}

			// Token: 0x0200033F RID: 831
			public class ResourcePackPublisherInstance : WorkshopHelper.UGCBased.APublisherInstance
			{
				// Token: 0x06002735 RID: 10037 RVA: 0x00559450 File Offset: 0x00557650
				public ResourcePackPublisherInstance(ResourcePack resourcePack)
				{
					this._resourcePack = resourcePack;
				}

				// Token: 0x06002736 RID: 10038 RVA: 0x0055945F File Offset: 0x0055765F
				protected override string GetHeaderText()
				{
					return TexturePackWorkshopEntry.GetHeaderTextFor(this._resourcePack, this._publishedFileID.m_PublishedFileId, this._entryData.Tags, this._publicity, this._entryData.PreviewImagePath);
				}

				// Token: 0x06002737 RID: 10039 RVA: 0x0000B7AA File Offset: 0x000099AA
				protected override void PrepareContentForUpdate()
				{
				}

				// Token: 0x04001F96 RID: 8086
				private ResourcePack _resourcePack;
			}

			// Token: 0x02000340 RID: 832
			public class WorldPublisherInstance : WorkshopHelper.UGCBased.APublisherInstance
			{
				// Token: 0x06002738 RID: 10040 RVA: 0x00559493 File Offset: 0x00557693
				public WorldPublisherInstance(WorldFileData world)
				{
					this._world = world;
				}

				// Token: 0x06002739 RID: 10041 RVA: 0x005594A2 File Offset: 0x005576A2
				protected override string GetHeaderText()
				{
					return WorldWorkshopEntry.GetHeaderTextFor(this._world, this._publishedFileID.m_PublishedFileId, this._entryData.Tags, this._publicity, this._entryData.PreviewImagePath);
				}

				// Token: 0x0600273A RID: 10042 RVA: 0x005594D8 File Offset: 0x005576D8
				protected override void PrepareContentForUpdate()
				{
					if (this._world.IsCloudSave)
					{
						FileUtilities.CopyToLocal(this._world.Path, this._entryData.ContentFolderPath + Path.DirectorySeparatorChar.ToString() + "world.wld");
						return;
					}
					FileUtilities.Copy(this._world.Path, this._entryData.ContentFolderPath + Path.DirectorySeparatorChar.ToString() + "world.wld", false);
				}

				// Token: 0x04001F97 RID: 8087
				private WorldFileData _world;
			}
		}
	}
}
