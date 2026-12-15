using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameContent.NetModules;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.Initializers;
using Terraria.Localization;
using Terraria.Net;
using Terraria.UI;

namespace Terraria.GameContent.Creative
{
	// Token: 0x020006F3 RID: 1779
	public class CreativePowers
	{
		// Token: 0x020006F4 RID: 1780
		public abstract class APerPlayerTogglePower : ICreativePower, IOnPlayerJoining
		{
			// Token: 0x17000469 RID: 1129
			// (get) Token: 0x0600384A RID: 14410 RVA: 0x005EEA44 File Offset: 0x005ECC44
			// (set) Token: 0x0600384B RID: 14411 RVA: 0x005EEA4C File Offset: 0x005ECC4C
			public ushort PowerId { get; set; }

			// Token: 0x1700046A RID: 1130
			// (get) Token: 0x0600384C RID: 14412 RVA: 0x005EEA55 File Offset: 0x005ECC55
			// (set) Token: 0x0600384D RID: 14413 RVA: 0x005EEA5D File Offset: 0x005ECC5D
			public string ServerConfigName { get; set; }

			// Token: 0x1700046B RID: 1131
			// (get) Token: 0x0600384E RID: 14414 RVA: 0x005EEA66 File Offset: 0x005ECC66
			// (set) Token: 0x0600384F RID: 14415 RVA: 0x005EEA6E File Offset: 0x005ECC6E
			public PowerPermissionLevel CurrentPermissionLevel { get; set; }

			// Token: 0x1700046C RID: 1132
			// (get) Token: 0x06003850 RID: 14416 RVA: 0x005EEA77 File Offset: 0x005ECC77
			// (set) Token: 0x06003851 RID: 14417 RVA: 0x005EEA7F File Offset: 0x005ECC7F
			public PowerPermissionLevel DefaultPermissionLevel { get; set; }

			// Token: 0x06003852 RID: 14418 RVA: 0x005EEA88 File Offset: 0x005ECC88
			public bool IsEnabledForPlayer(int playerIndex)
			{
				return this._perPlayerIsEnabled.IndexInRange(playerIndex) && this._perPlayerIsEnabled[playerIndex];
			}

			// Token: 0x06003853 RID: 14419 RVA: 0x005EEAA4 File Offset: 0x005ECCA4
			public void DeserializeNetMessage(BinaryReader reader, int userId)
			{
				CreativePowers.APerPlayerTogglePower.SubMessageType subMessageType = (CreativePowers.APerPlayerTogglePower.SubMessageType)reader.ReadByte();
				if (subMessageType == CreativePowers.APerPlayerTogglePower.SubMessageType.SyncEveryone)
				{
					this.Deserialize_SyncEveryone(reader, userId);
					return;
				}
				if (subMessageType != CreativePowers.APerPlayerTogglePower.SubMessageType.SyncOnePlayer)
				{
					return;
				}
				int playerIndex = (int)reader.ReadByte();
				bool state = reader.ReadBoolean();
				if (Main.netMode == 2)
				{
					playerIndex = userId;
					if (!CreativePowersHelper.IsAvailableForPlayer(this, playerIndex))
					{
						return;
					}
				}
				this.SetEnabledState(playerIndex, state);
			}

			// Token: 0x06003854 RID: 14420 RVA: 0x005EEAF4 File Offset: 0x005ECCF4
			private void Deserialize_SyncEveryone(BinaryReader reader, int userId)
			{
				int num = (int)Math.Ceiling((double)((float)this._perPlayerIsEnabled.Length / 8f));
				if (Main.netMode == 2 && !CreativePowersHelper.IsAvailableForPlayer(this, userId))
				{
					reader.ReadBytes(num);
					return;
				}
				for (int i = 0; i < num; i++)
				{
					BitsByte bitsByte = reader.ReadByte();
					for (int j = 0; j < 8; j++)
					{
						int num2 = i * 8 + j;
						if (num2 != Main.myPlayer)
						{
							if (num2 >= this._perPlayerIsEnabled.Length)
							{
								break;
							}
							this.SetEnabledState(num2, bitsByte[j]);
						}
					}
				}
			}

			// Token: 0x06003855 RID: 14421 RVA: 0x005EEB84 File Offset: 0x005ECD84
			public void SetEnabledState(int playerIndex, bool state)
			{
				this._perPlayerIsEnabled[playerIndex] = state;
				if (Main.netMode == 2)
				{
					NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 3);
					packet.Writer.Write(1);
					packet.Writer.Write((byte)playerIndex);
					packet.Writer.Write(state);
					NetManager.Instance.Broadcast(packet, -1);
				}
			}

			// Token: 0x06003856 RID: 14422 RVA: 0x005EEBE3 File Offset: 0x005ECDE3
			public void DebugCall()
			{
				this.RequestUse();
			}

			// Token: 0x06003857 RID: 14423 RVA: 0x005EEBEC File Offset: 0x005ECDEC
			internal void RequestUse()
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 3);
				packet.Writer.Write(1);
				packet.Writer.Write((byte)Main.myPlayer);
				packet.Writer.Write(!this._perPlayerIsEnabled[Main.myPlayer]);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x06003858 RID: 14424 RVA: 0x005EEC4C File Offset: 0x005ECE4C
			public void Reset()
			{
				for (int i = 0; i < this._perPlayerIsEnabled.Length; i++)
				{
					this._perPlayerIsEnabled[i] = this._defaultToggleState;
				}
			}

			// Token: 0x06003859 RID: 14425 RVA: 0x005EEC7C File Offset: 0x005ECE7C
			public void OnPlayerJoining(int playerIndex)
			{
				int num = (int)Math.Ceiling((double)((float)this._perPlayerIsEnabled.Length / 8f));
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, num + 1);
				packet.Writer.Write(0);
				for (int i = 0; i < num; i++)
				{
					BitsByte bb = 0;
					for (int j = 0; j < 8; j++)
					{
						int num2 = i * 8 + j;
						if (num2 >= this._perPlayerIsEnabled.Length)
						{
							break;
						}
						bb[j] = this._perPlayerIsEnabled[num2];
					}
					packet.Writer.Write(bb);
				}
				NetManager.Instance.SendToClient(packet, playerIndex);
			}

			// Token: 0x0600385A RID: 14426 RVA: 0x005EED24 File Offset: 0x005ECF24
			public void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements)
			{
				GroupOptionButton<bool> groupOptionButton = CreativePowersHelper.CreateToggleButton(info);
				CreativePowersHelper.UpdateUnlockStateByPower(this, groupOptionButton, Main.OurFavoriteColor);
				groupOptionButton.Append(CreativePowersHelper.GetIconImage(this._iconLocation));
				groupOptionButton.OnLeftClick += this.button_OnClick;
				groupOptionButton.OnUpdate += this.button_OnUpdate;
				elements.Add(groupOptionButton);
			}

			// Token: 0x0600385B RID: 14427 RVA: 0x005EED80 File Offset: 0x005ECF80
			private void button_OnUpdate(UIElement affectedElement)
			{
				bool currentOption = this._perPlayerIsEnabled[Main.myPlayer];
				GroupOptionButton<bool> groupOptionButton = affectedElement as GroupOptionButton<bool>;
				groupOptionButton.SetCurrentOption(currentOption);
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue(groupOptionButton.IsSelected ? (this._powerNameKey + "_Enabled") : (this._powerNameKey + "_Disabled"));
					CreativePowersHelper.AddDescriptionIfNeeded(ref textValue, this._powerNameKey + "_Description");
					CreativePowersHelper.AddUnlockTextIfNeeded(ref textValue, this.GetIsUnlocked(), this._powerNameKey + "_Unlock");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref textValue);
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x0600385C RID: 14428 RVA: 0x005EEE2E File Offset: 0x005ED02E
			private void button_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				if (!this.GetIsUnlocked())
				{
					return;
				}
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				this.RequestUse();
			}

			// Token: 0x0600385D RID: 14429
			public abstract bool GetIsUnlocked();

			// Token: 0x04006608 RID: 26120
			internal string _powerNameKey;

			// Token: 0x04006609 RID: 26121
			internal Point _iconLocation;

			// Token: 0x0400660A RID: 26122
			internal bool _defaultToggleState;

			// Token: 0x0400660B RID: 26123
			private bool[] _perPlayerIsEnabled = new bool[255];

			// Token: 0x020006F5 RID: 1781
			private enum SubMessageType : byte
			{
				// Token: 0x0400660D RID: 26125
				SyncEveryone,
				// Token: 0x0400660E RID: 26126
				SyncOnePlayer
			}
		}

		// Token: 0x020006F6 RID: 1782
		public abstract class APerPlayerSliderPower : ICreativePower, IOnPlayerJoining, IProvideSliderElement, IPowerSubcategoryElement
		{
			// Token: 0x1700046D RID: 1133
			// (get) Token: 0x0600385F RID: 14431 RVA: 0x005EEE65 File Offset: 0x005ED065
			// (set) Token: 0x06003860 RID: 14432 RVA: 0x005EEE6D File Offset: 0x005ED06D
			public ushort PowerId { get; set; }

			// Token: 0x1700046E RID: 1134
			// (get) Token: 0x06003861 RID: 14433 RVA: 0x005EEE76 File Offset: 0x005ED076
			// (set) Token: 0x06003862 RID: 14434 RVA: 0x005EEE7E File Offset: 0x005ED07E
			public string ServerConfigName { get; set; }

			// Token: 0x1700046F RID: 1135
			// (get) Token: 0x06003863 RID: 14435 RVA: 0x005EEE87 File Offset: 0x005ED087
			// (set) Token: 0x06003864 RID: 14436 RVA: 0x005EEE8F File Offset: 0x005ED08F
			public PowerPermissionLevel CurrentPermissionLevel { get; set; }

			// Token: 0x17000470 RID: 1136
			// (get) Token: 0x06003865 RID: 14437 RVA: 0x005EEE98 File Offset: 0x005ED098
			// (set) Token: 0x06003866 RID: 14438 RVA: 0x005EEEA0 File Offset: 0x005ED0A0
			public PowerPermissionLevel DefaultPermissionLevel { get; set; }

			// Token: 0x06003867 RID: 14439 RVA: 0x005EEEA9 File Offset: 0x005ED0A9
			public bool GetRemappedSliderValueFor(int playerIndex, out float value)
			{
				value = 0f;
				if (!this._cachePerPlayer.IndexInRange(playerIndex))
				{
					return false;
				}
				value = this.RemapSliderValueToPowerValue(this._cachePerPlayer[playerIndex]);
				return true;
			}

			// Token: 0x06003868 RID: 14440
			public abstract float RemapSliderValueToPowerValue(float sliderValue);

			// Token: 0x06003869 RID: 14441 RVA: 0x005EEED4 File Offset: 0x005ED0D4
			public void DeserializeNetMessage(BinaryReader reader, int userId)
			{
				int num = (int)reader.ReadByte();
				float num2 = reader.ReadSingle();
				if (Main.netMode == 2)
				{
					num = userId;
					if (!CreativePowersHelper.IsAvailableForPlayer(this, num))
					{
						return;
					}
				}
				this._cachePerPlayer[num] = num2;
				if (num == Main.myPlayer)
				{
					this._sliderCurrentValueCache = num2;
					this.UpdateInfoFromSliderValueCache();
				}
			}

			// Token: 0x0600386A RID: 14442
			internal abstract void UpdateInfoFromSliderValueCache();

			// Token: 0x0600386B RID: 14443 RVA: 0x0055E538 File Offset: 0x0055C738
			public void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600386C RID: 14444 RVA: 0x005EEF24 File Offset: 0x005ED124
			public void DebugCall()
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 5);
				packet.Writer.Write((byte)Main.myPlayer);
				packet.Writer.Write(0f);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x0600386D RID: 14445
			public abstract UIElement ProvideSlider();

			// Token: 0x0600386E RID: 14446 RVA: 0x005EEF6C File Offset: 0x005ED16C
			internal float GetSliderValue()
			{
				if (Main.netMode == 1 && this._needsToCommitChange)
				{
					return this._currentTargetValue;
				}
				return this._sliderCurrentValueCache;
			}

			// Token: 0x0600386F RID: 14447 RVA: 0x005EEF8B File Offset: 0x005ED18B
			internal void SetValueKeyboard(float value)
			{
				if (value == this._currentTargetValue)
				{
					return;
				}
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				this._currentTargetValue = value;
				this._needsToCommitChange = true;
			}

			// Token: 0x06003870 RID: 14448 RVA: 0x005EEFB4 File Offset: 0x005ED1B4
			internal void SetValueGamepad()
			{
				float sliderValue = this.GetSliderValue();
				float num = UILinksInitializer.HandleSliderVerticalInput(sliderValue, 0f, 1f, PlayerInput.CurrentProfile.InterfaceDeadzoneX, 0.35f);
				if (num != sliderValue)
				{
					this.SetValueKeyboard(num);
				}
			}

			// Token: 0x06003871 RID: 14449 RVA: 0x005EEFF3 File Offset: 0x005ED1F3
			public void PushChangeAndSetSlider(float value)
			{
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				value = MathHelper.Clamp(value, 0f, 1f);
				this._sliderCurrentValueCache = value;
				this._currentTargetValue = value;
				this.PushChange(value);
			}

			// Token: 0x06003872 RID: 14450 RVA: 0x005EF02C File Offset: 0x005ED22C
			public GroupOptionButton<int> GetOptionButton(CreativePowerUIElementRequestInfo info, int optionIndex, int currentOptionIndex)
			{
				GroupOptionButton<int> groupOptionButton = CreativePowersHelper.CreateCategoryButton<int>(info, optionIndex, currentOptionIndex);
				CreativePowersHelper.UpdateUnlockStateByPower(this, groupOptionButton, CreativePowersHelper.CommonSelectedColor);
				groupOptionButton.Append(CreativePowersHelper.GetIconImage(this._iconLocation));
				groupOptionButton.OnUpdate += this.categoryButton_OnUpdate;
				return groupOptionButton;
			}

			// Token: 0x06003873 RID: 14451 RVA: 0x005EF074 File Offset: 0x005ED274
			private void categoryButton_OnUpdate(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					GroupOptionButton<int> groupOptionButton = affectedElement as GroupOptionButton<int>;
					string textValue = Language.GetTextValue(this._powerNameKey + (groupOptionButton.IsSelected ? "_Opened" : "_Closed"));
					CreativePowersHelper.AddDescriptionIfNeeded(ref textValue, this._powerNameKey + "_Description");
					CreativePowersHelper.AddUnlockTextIfNeeded(ref textValue, this.GetIsUnlocked(), this._powerNameKey + "_Unlock");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref textValue);
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
				this.AttemptPushingChange();
			}

			// Token: 0x06003874 RID: 14452 RVA: 0x005EF10C File Offset: 0x005ED30C
			private void AttemptPushingChange()
			{
				if (!this._needsToCommitChange)
				{
					return;
				}
				if (DateTime.UtcNow.CompareTo(this._nextTimeWeCanPush) == -1)
				{
					return;
				}
				this.PushChange(this._currentTargetValue);
			}

			// Token: 0x06003875 RID: 14453 RVA: 0x005EF148 File Offset: 0x005ED348
			internal void PushChange(float newSliderValue)
			{
				this._needsToCommitChange = false;
				this._sliderCurrentValueCache = newSliderValue;
				this._nextTimeWeCanPush = DateTime.UtcNow;
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 5);
				packet.Writer.Write((byte)Main.myPlayer);
				packet.Writer.Write(newSliderValue);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x06003876 RID: 14454 RVA: 0x005EF1A8 File Offset: 0x005ED3A8
			public virtual void Reset()
			{
				for (int i = 0; i < this._cachePerPlayer.Length; i++)
				{
					this.ResetForPlayer(i);
				}
			}

			// Token: 0x06003877 RID: 14455 RVA: 0x005EF1CF File Offset: 0x005ED3CF
			public virtual void ResetForPlayer(int playerIndex)
			{
				this._cachePerPlayer[playerIndex] = this._sliderDefaultValue;
				if (playerIndex == Main.myPlayer)
				{
					this._sliderCurrentValueCache = this._sliderDefaultValue;
					this._currentTargetValue = this._sliderDefaultValue;
				}
			}

			// Token: 0x06003878 RID: 14456 RVA: 0x005EF1FF File Offset: 0x005ED3FF
			public void OnPlayerJoining(int playerIndex)
			{
				this.ResetForPlayer(playerIndex);
			}

			// Token: 0x06003879 RID: 14457
			public abstract bool GetIsUnlocked();

			// Token: 0x04006613 RID: 26131
			internal Point _iconLocation;

			// Token: 0x04006614 RID: 26132
			internal float _sliderCurrentValueCache;

			// Token: 0x04006615 RID: 26133
			internal string _powerNameKey;

			// Token: 0x04006616 RID: 26134
			internal float[] _cachePerPlayer = new float[256];

			// Token: 0x04006617 RID: 26135
			internal float _sliderDefaultValue;

			// Token: 0x04006618 RID: 26136
			private float _currentTargetValue;

			// Token: 0x04006619 RID: 26137
			private bool _needsToCommitChange;

			// Token: 0x0400661A RID: 26138
			private DateTime _nextTimeWeCanPush = DateTime.UtcNow;
		}

		// Token: 0x020006F7 RID: 1783
		public abstract class ASharedButtonPower : ICreativePower
		{
			// Token: 0x17000471 RID: 1137
			// (get) Token: 0x0600387B RID: 14459 RVA: 0x005EF22B File Offset: 0x005ED42B
			// (set) Token: 0x0600387C RID: 14460 RVA: 0x005EF233 File Offset: 0x005ED433
			public ushort PowerId { get; set; }

			// Token: 0x17000472 RID: 1138
			// (get) Token: 0x0600387D RID: 14461 RVA: 0x005EF23C File Offset: 0x005ED43C
			// (set) Token: 0x0600387E RID: 14462 RVA: 0x005EF244 File Offset: 0x005ED444
			public string ServerConfigName { get; set; }

			// Token: 0x17000473 RID: 1139
			// (get) Token: 0x0600387F RID: 14463 RVA: 0x005EF24D File Offset: 0x005ED44D
			// (set) Token: 0x06003880 RID: 14464 RVA: 0x005EF255 File Offset: 0x005ED455
			public PowerPermissionLevel CurrentPermissionLevel { get; set; }

			// Token: 0x17000474 RID: 1140
			// (get) Token: 0x06003881 RID: 14465 RVA: 0x005EF25E File Offset: 0x005ED45E
			// (set) Token: 0x06003882 RID: 14466 RVA: 0x005EF266 File Offset: 0x005ED466
			public PowerPermissionLevel DefaultPermissionLevel { get; set; }

			// Token: 0x06003883 RID: 14467 RVA: 0x005EF26F File Offset: 0x005ED46F
			public ASharedButtonPower()
			{
				this.OnCreation();
			}

			// Token: 0x06003884 RID: 14468 RVA: 0x005EF280 File Offset: 0x005ED480
			public void RequestUse()
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 0);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x06003885 RID: 14469 RVA: 0x005EF2A5 File Offset: 0x005ED4A5
			public void DeserializeNetMessage(BinaryReader reader, int userId)
			{
				if (Main.netMode == 2 && !CreativePowersHelper.IsAvailableForPlayer(this, userId))
				{
					return;
				}
				this.UsePower();
			}

			// Token: 0x06003886 RID: 14470
			internal abstract void UsePower();

			// Token: 0x06003887 RID: 14471
			internal abstract void OnCreation();

			// Token: 0x06003888 RID: 14472 RVA: 0x005EF2C0 File Offset: 0x005ED4C0
			public void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements)
			{
				GroupOptionButton<bool> groupOptionButton = CreativePowersHelper.CreateSimpleButton(info);
				CreativePowersHelper.UpdateUnlockStateByPower(this, groupOptionButton, CreativePowersHelper.CommonSelectedColor);
				groupOptionButton.Append(CreativePowersHelper.GetIconImage(this._iconLocation));
				groupOptionButton.OnLeftClick += this.button_OnClick;
				groupOptionButton.OnUpdate += this.button_OnUpdate;
				elements.Add(groupOptionButton);
			}

			// Token: 0x06003889 RID: 14473 RVA: 0x005EF31C File Offset: 0x005ED51C
			private void button_OnUpdate(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue(this._powerNameKey);
					CreativePowersHelper.AddDescriptionIfNeeded(ref textValue, this._descriptionKey);
					CreativePowersHelper.AddUnlockTextIfNeeded(ref textValue, this.GetIsUnlocked(), this._powerNameKey + "_Unlock");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref textValue);
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x0600388A RID: 14474 RVA: 0x005EF381 File Offset: 0x005ED581
			private void button_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				this.RequestUse();
			}

			// Token: 0x0600388B RID: 14475
			public abstract bool GetIsUnlocked();

			// Token: 0x0400661F RID: 26143
			internal Point _iconLocation;

			// Token: 0x04006620 RID: 26144
			internal string _powerNameKey;

			// Token: 0x04006621 RID: 26145
			internal string _descriptionKey;
		}

		// Token: 0x020006F8 RID: 1784
		public abstract class ASharedTogglePower : ICreativePower, IOnPlayerJoining
		{
			// Token: 0x17000475 RID: 1141
			// (get) Token: 0x0600388C RID: 14476 RVA: 0x005EF397 File Offset: 0x005ED597
			// (set) Token: 0x0600388D RID: 14477 RVA: 0x005EF39F File Offset: 0x005ED59F
			public ushort PowerId { get; set; }

			// Token: 0x17000476 RID: 1142
			// (get) Token: 0x0600388E RID: 14478 RVA: 0x005EF3A8 File Offset: 0x005ED5A8
			// (set) Token: 0x0600388F RID: 14479 RVA: 0x005EF3B0 File Offset: 0x005ED5B0
			public string ServerConfigName { get; set; }

			// Token: 0x17000477 RID: 1143
			// (get) Token: 0x06003890 RID: 14480 RVA: 0x005EF3B9 File Offset: 0x005ED5B9
			// (set) Token: 0x06003891 RID: 14481 RVA: 0x005EF3C1 File Offset: 0x005ED5C1
			public PowerPermissionLevel CurrentPermissionLevel { get; set; }

			// Token: 0x17000478 RID: 1144
			// (get) Token: 0x06003892 RID: 14482 RVA: 0x005EF3CA File Offset: 0x005ED5CA
			// (set) Token: 0x06003893 RID: 14483 RVA: 0x005EF3D2 File Offset: 0x005ED5D2
			public PowerPermissionLevel DefaultPermissionLevel { get; set; }

			// Token: 0x17000479 RID: 1145
			// (get) Token: 0x06003894 RID: 14484 RVA: 0x005EF3DB File Offset: 0x005ED5DB
			// (set) Token: 0x06003895 RID: 14485 RVA: 0x005EF3E3 File Offset: 0x005ED5E3
			public bool Enabled { get; private set; }

			// Token: 0x06003896 RID: 14486 RVA: 0x005EF3EC File Offset: 0x005ED5EC
			public void SetPowerInfo(bool enabled)
			{
				this.Enabled = enabled;
			}

			// Token: 0x06003897 RID: 14487 RVA: 0x005EF3F5 File Offset: 0x005ED5F5
			public void Reset()
			{
				this.Enabled = false;
			}

			// Token: 0x06003898 RID: 14488 RVA: 0x005EF400 File Offset: 0x005ED600
			public void OnPlayerJoining(int playerIndex)
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 1);
				packet.Writer.Write(this.Enabled);
				NetManager.Instance.SendToClient(packet, playerIndex);
			}

			// Token: 0x06003899 RID: 14489 RVA: 0x005EF438 File Offset: 0x005ED638
			public void DeserializeNetMessage(BinaryReader reader, int userId)
			{
				bool powerInfo = reader.ReadBoolean();
				if (Main.netMode == 2 && !CreativePowersHelper.IsAvailableForPlayer(this, userId))
				{
					return;
				}
				this.SetPowerInfo(powerInfo);
				if (Main.netMode == 2)
				{
					NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 1);
					packet.Writer.Write(this.Enabled);
					NetManager.Instance.Broadcast(packet, -1);
				}
			}

			// Token: 0x0600389A RID: 14490 RVA: 0x005EF498 File Offset: 0x005ED698
			private void RequestUse()
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 1);
				packet.Writer.Write(!this.Enabled);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x0600389B RID: 14491 RVA: 0x005EF4D4 File Offset: 0x005ED6D4
			public void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements)
			{
				GroupOptionButton<bool> groupOptionButton = CreativePowersHelper.CreateToggleButton(info);
				CreativePowersHelper.UpdateUnlockStateByPower(this, groupOptionButton, Main.OurFavoriteColor);
				this.CustomizeButton(groupOptionButton);
				groupOptionButton.OnLeftClick += this.button_OnClick;
				groupOptionButton.OnUpdate += this.button_OnUpdate;
				elements.Add(groupOptionButton);
			}

			// Token: 0x0600389C RID: 14492 RVA: 0x005EF528 File Offset: 0x005ED728
			private void button_OnUpdate(UIElement affectedElement)
			{
				bool enabled = this.Enabled;
				GroupOptionButton<bool> groupOptionButton = affectedElement as GroupOptionButton<bool>;
				groupOptionButton.SetCurrentOption(enabled);
				if (affectedElement.IsMouseHovering)
				{
					string buttonTextKey = this.GetButtonTextKey();
					string textValue = Language.GetTextValue(buttonTextKey + (groupOptionButton.IsSelected ? "_Enabled" : "_Disabled"));
					CreativePowersHelper.AddDescriptionIfNeeded(ref textValue, buttonTextKey + "_Description");
					CreativePowersHelper.AddUnlockTextIfNeeded(ref textValue, this.GetIsUnlocked(), buttonTextKey + "_Unlock");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref textValue);
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x0600389D RID: 14493 RVA: 0x005EF5BD File Offset: 0x005ED7BD
			private void button_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				this.RequestUse();
			}

			// Token: 0x0600389E RID: 14494
			internal abstract void CustomizeButton(UIElement button);

			// Token: 0x0600389F RID: 14495
			internal abstract string GetButtonTextKey();

			// Token: 0x060038A0 RID: 14496
			public abstract bool GetIsUnlocked();
		}

		// Token: 0x020006F9 RID: 1785
		public abstract class ASharedSliderPower : ICreativePower, IOnPlayerJoining, IProvideSliderElement, IPowerSubcategoryElement
		{
			// Token: 0x1700047A RID: 1146
			// (get) Token: 0x060038A2 RID: 14498 RVA: 0x005EF5D3 File Offset: 0x005ED7D3
			// (set) Token: 0x060038A3 RID: 14499 RVA: 0x005EF5DB File Offset: 0x005ED7DB
			public ushort PowerId { get; set; }

			// Token: 0x1700047B RID: 1147
			// (get) Token: 0x060038A4 RID: 14500 RVA: 0x005EF5E4 File Offset: 0x005ED7E4
			// (set) Token: 0x060038A5 RID: 14501 RVA: 0x005EF5EC File Offset: 0x005ED7EC
			public string ServerConfigName { get; set; }

			// Token: 0x1700047C RID: 1148
			// (get) Token: 0x060038A6 RID: 14502 RVA: 0x005EF5F5 File Offset: 0x005ED7F5
			// (set) Token: 0x060038A7 RID: 14503 RVA: 0x005EF5FD File Offset: 0x005ED7FD
			public PowerPermissionLevel CurrentPermissionLevel { get; set; }

			// Token: 0x1700047D RID: 1149
			// (get) Token: 0x060038A8 RID: 14504 RVA: 0x005EF606 File Offset: 0x005ED806
			// (set) Token: 0x060038A9 RID: 14505 RVA: 0x005EF60E File Offset: 0x005ED80E
			public PowerPermissionLevel DefaultPermissionLevel { get; set; }

			// Token: 0x060038AA RID: 14506 RVA: 0x005EF618 File Offset: 0x005ED818
			public void DeserializeNetMessage(BinaryReader reader, int userId)
			{
				float num = reader.ReadSingle();
				if (Main.netMode == 2 && !CreativePowersHelper.IsAvailableForPlayer(this, userId))
				{
					return;
				}
				this._sliderCurrentValueCache = num;
				this.UpdateInfoFromSliderValueCache();
				if (Main.netMode == 2)
				{
					NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 4);
					packet.Writer.Write(num);
					NetManager.Instance.Broadcast(packet, -1);
				}
			}

			// Token: 0x060038AB RID: 14507
			internal abstract void UpdateInfoFromSliderValueCache();

			// Token: 0x060038AC RID: 14508 RVA: 0x0055E538 File Offset: 0x0055C738
			public void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements)
			{
				throw new NotImplementedException();
			}

			// Token: 0x060038AD RID: 14509 RVA: 0x005EF67C File Offset: 0x005ED87C
			public void DebugCall()
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 4);
				packet.Writer.Write(0f);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x060038AE RID: 14510
			public abstract UIElement ProvideSlider();

			// Token: 0x060038AF RID: 14511 RVA: 0x005EF6B2 File Offset: 0x005ED8B2
			internal float GetSliderValue()
			{
				if (Main.netMode == 1 && this._needsToCommitChange)
				{
					return this._currentTargetValue;
				}
				return this.GetSliderValueInner();
			}

			// Token: 0x060038B0 RID: 14512 RVA: 0x005EF6D1 File Offset: 0x005ED8D1
			internal virtual float GetSliderValueInner()
			{
				return this._sliderCurrentValueCache;
			}

			// Token: 0x060038B1 RID: 14513 RVA: 0x005EF6D9 File Offset: 0x005ED8D9
			internal void SetValueKeyboard(float value)
			{
				if (value == this._currentTargetValue)
				{
					return;
				}
				this.SetValueKeyboardForced(value);
			}

			// Token: 0x060038B2 RID: 14514 RVA: 0x005EF6EC File Offset: 0x005ED8EC
			internal void SetValueKeyboardForced(float value)
			{
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				this._currentTargetValue = value;
				this._needsToCommitChange = true;
			}

			// Token: 0x060038B3 RID: 14515 RVA: 0x005EF70C File Offset: 0x005ED90C
			internal void SetValueGamepad()
			{
				float sliderValue = this.GetSliderValue();
				float num = UILinksInitializer.HandleSliderVerticalInput(sliderValue, 0f, 1f, PlayerInput.CurrentProfile.InterfaceDeadzoneX, 0.35f);
				if (num != sliderValue)
				{
					this.SetValueKeyboard(num);
				}
			}

			// Token: 0x060038B4 RID: 14516 RVA: 0x005EF74C File Offset: 0x005ED94C
			public GroupOptionButton<int> GetOptionButton(CreativePowerUIElementRequestInfo info, int optionIndex, int currentOptionIndex)
			{
				GroupOptionButton<int> groupOptionButton = CreativePowersHelper.CreateCategoryButton<int>(info, optionIndex, currentOptionIndex);
				CreativePowersHelper.UpdateUnlockStateByPower(this, groupOptionButton, CreativePowersHelper.CommonSelectedColor);
				groupOptionButton.Append(CreativePowersHelper.GetIconImage(this._iconLocation));
				groupOptionButton.OnUpdate += this.categoryButton_OnUpdate;
				return groupOptionButton;
			}

			// Token: 0x060038B5 RID: 14517 RVA: 0x005EF794 File Offset: 0x005ED994
			private void categoryButton_OnUpdate(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					GroupOptionButton<int> groupOptionButton = affectedElement as GroupOptionButton<int>;
					string textValue = Language.GetTextValue(this._powerNameKey + (groupOptionButton.IsSelected ? "_Opened" : "_Closed"));
					CreativePowersHelper.AddDescriptionIfNeeded(ref textValue, this._powerNameKey + "_Description");
					CreativePowersHelper.AddUnlockTextIfNeeded(ref textValue, this.GetIsUnlocked(), this._powerNameKey + "_Unlock");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref textValue);
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
				this.AttemptPushingChange();
			}

			// Token: 0x060038B6 RID: 14518 RVA: 0x005EF82C File Offset: 0x005EDA2C
			private void AttemptPushingChange()
			{
				if (!this._needsToCommitChange)
				{
					return;
				}
				if (DateTime.UtcNow.CompareTo(this._nextTimeWeCanPush) == -1)
				{
					return;
				}
				this._needsToCommitChange = false;
				this._sliderCurrentValueCache = this._currentTargetValue;
				this._nextTimeWeCanPush = DateTime.UtcNow;
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 4);
				packet.Writer.Write(this._currentTargetValue);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x060038B7 RID: 14519 RVA: 0x005EF8A1 File Offset: 0x005EDAA1
			public virtual void Reset()
			{
				this._sliderCurrentValueCache = 0f;
			}

			// Token: 0x060038B8 RID: 14520 RVA: 0x005EF8B0 File Offset: 0x005EDAB0
			public void OnPlayerJoining(int playerIndex)
			{
				if (!this._syncToJoiningPlayers)
				{
					return;
				}
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 4);
				packet.Writer.Write(this._sliderCurrentValueCache);
				NetManager.Instance.SendToClient(packet, playerIndex);
			}

			// Token: 0x060038B9 RID: 14521
			public abstract bool GetIsUnlocked();

			// Token: 0x0400662B RID: 26155
			internal Point _iconLocation;

			// Token: 0x0400662C RID: 26156
			internal float _sliderCurrentValueCache;

			// Token: 0x0400662D RID: 26157
			internal string _powerNameKey;

			// Token: 0x0400662E RID: 26158
			internal bool _syncToJoiningPlayers = true;

			// Token: 0x0400662F RID: 26159
			internal float _currentTargetValue;

			// Token: 0x04006630 RID: 26160
			private bool _needsToCommitChange;

			// Token: 0x04006631 RID: 26161
			private DateTime _nextTimeWeCanPush = DateTime.UtcNow;
		}

		// Token: 0x020006FA RID: 1786
		public class GodmodePower : CreativePowers.APerPlayerTogglePower, IPersistentPerPlayerContent
		{
			// Token: 0x060038BB RID: 14523 RVA: 0x005EF90B File Offset: 0x005EDB0B
			public GodmodePower()
			{
				this._powerNameKey = "CreativePowers.Godmode";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.Godmode;
			}

			// Token: 0x060038BC RID: 14524 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x060038BD RID: 14525 RVA: 0x005EF92C File Offset: 0x005EDB2C
			public void Save(Player player, BinaryWriter writer)
			{
				bool value = base.IsEnabledForPlayer(Main.myPlayer);
				writer.Write(value);
			}

			// Token: 0x060038BE RID: 14526 RVA: 0x005EF94C File Offset: 0x005EDB4C
			public void ResetDataForNewPlayer(Player player)
			{
				player.savedPerPlayerFieldsThatArentInThePlayerClass.godmodePowerEnabled = this._defaultToggleState;
			}

			// Token: 0x060038BF RID: 14527 RVA: 0x005EF960 File Offset: 0x005EDB60
			public void Load(Player player, BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool godmodePowerEnabled = reader.ReadBoolean();
				player.savedPerPlayerFieldsThatArentInThePlayerClass.godmodePowerEnabled = godmodePowerEnabled;
			}

			// Token: 0x060038C0 RID: 14528 RVA: 0x005EF980 File Offset: 0x005EDB80
			public void ApplyLoadedDataToOutOfPlayerFields(Player player)
			{
				if (player.savedPerPlayerFieldsThatArentInThePlayerClass.godmodePowerEnabled != base.IsEnabledForPlayer(player.whoAmI))
				{
					base.RequestUse();
				}
			}
		}

		// Token: 0x020006FB RID: 1787
		public class FarPlacementRangePower : CreativePowers.APerPlayerTogglePower, IPersistentPerPlayerContent
		{
			// Token: 0x060038C1 RID: 14529 RVA: 0x005EF9A1 File Offset: 0x005EDBA1
			public FarPlacementRangePower()
			{
				this._powerNameKey = "CreativePowers.InfinitePlacementRange";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.BlockPlacementRange;
				this._defaultToggleState = true;
			}

			// Token: 0x060038C2 RID: 14530 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x060038C3 RID: 14531 RVA: 0x005EF9C8 File Offset: 0x005EDBC8
			public void Save(Player player, BinaryWriter writer)
			{
				bool value = base.IsEnabledForPlayer(Main.myPlayer);
				writer.Write(value);
			}

			// Token: 0x060038C4 RID: 14532 RVA: 0x005EF9E8 File Offset: 0x005EDBE8
			public void ResetDataForNewPlayer(Player player)
			{
				player.savedPerPlayerFieldsThatArentInThePlayerClass.farPlacementRangePowerEnabled = this._defaultToggleState;
			}

			// Token: 0x060038C5 RID: 14533 RVA: 0x005EF9FC File Offset: 0x005EDBFC
			public void Load(Player player, BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool farPlacementRangePowerEnabled = reader.ReadBoolean();
				player.savedPerPlayerFieldsThatArentInThePlayerClass.farPlacementRangePowerEnabled = farPlacementRangePowerEnabled;
			}

			// Token: 0x060038C6 RID: 14534 RVA: 0x005EFA1C File Offset: 0x005EDC1C
			public void ApplyLoadedDataToOutOfPlayerFields(Player player)
			{
				if (player.savedPerPlayerFieldsThatArentInThePlayerClass.farPlacementRangePowerEnabled != base.IsEnabledForPlayer(player.whoAmI))
				{
					base.RequestUse();
				}
			}
		}

		// Token: 0x020006FC RID: 1788
		public class StartDayImmediately : CreativePowers.ASharedButtonPower
		{
			// Token: 0x060038C7 RID: 14535 RVA: 0x005EFA3D File Offset: 0x005EDC3D
			internal override void UsePower()
			{
				if (Main.netMode == 1)
				{
					return;
				}
				Main.SkipToTime(0, true);
			}

			// Token: 0x060038C8 RID: 14536 RVA: 0x005EFA4F File Offset: 0x005EDC4F
			internal override void OnCreation()
			{
				this._powerNameKey = "CreativePowers.StartDayImmediately";
				this._descriptionKey = this._powerNameKey + "_Description";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.TimeDawn;
			}

			// Token: 0x060038C9 RID: 14537 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}
		}

		// Token: 0x020006FD RID: 1789
		public class StartNightImmediately : CreativePowers.ASharedButtonPower
		{
			// Token: 0x060038CB RID: 14539 RVA: 0x005EFA85 File Offset: 0x005EDC85
			internal override void UsePower()
			{
				if (Main.netMode == 1)
				{
					return;
				}
				Main.SkipToTime(0, false);
			}

			// Token: 0x060038CC RID: 14540 RVA: 0x005EFA97 File Offset: 0x005EDC97
			internal override void OnCreation()
			{
				this._powerNameKey = "CreativePowers.StartNightImmediately";
				this._descriptionKey = this._powerNameKey + "_Description";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.TimeDusk;
			}

			// Token: 0x060038CD RID: 14541 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}
		}

		// Token: 0x020006FE RID: 1790
		public class StartNoonImmediately : CreativePowers.ASharedButtonPower
		{
			// Token: 0x060038CF RID: 14543 RVA: 0x005EFAC5 File Offset: 0x005EDCC5
			internal override void UsePower()
			{
				if (Main.netMode == 1)
				{
					return;
				}
				Main.SkipToTime(27000, true);
			}

			// Token: 0x060038D0 RID: 14544 RVA: 0x005EFADB File Offset: 0x005EDCDB
			internal override void OnCreation()
			{
				this._powerNameKey = "CreativePowers.StartNoonImmediately";
				this._descriptionKey = this._powerNameKey + "_Description";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.TimeNoon;
			}

			// Token: 0x060038D1 RID: 14545 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}
		}

		// Token: 0x020006FF RID: 1791
		public class StartMidnightImmediately : CreativePowers.ASharedButtonPower
		{
			// Token: 0x060038D3 RID: 14547 RVA: 0x005EFB09 File Offset: 0x005EDD09
			internal override void UsePower()
			{
				if (Main.netMode == 1)
				{
					return;
				}
				Main.SkipToTime(16200, false);
			}

			// Token: 0x060038D4 RID: 14548 RVA: 0x005EFB1F File Offset: 0x005EDD1F
			internal override void OnCreation()
			{
				this._powerNameKey = "CreativePowers.StartMidnightImmediately";
				this._descriptionKey = this._powerNameKey + "_Description";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.TimeMidnight;
			}

			// Token: 0x060038D5 RID: 14549 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}
		}

		// Token: 0x02000700 RID: 1792
		public class ModifyTimeRate : CreativePowers.ASharedSliderPower, IPersistentPerWorldContent
		{
			// Token: 0x1700047E RID: 1150
			// (get) Token: 0x060038D7 RID: 14551 RVA: 0x005EFB4D File Offset: 0x005EDD4D
			// (set) Token: 0x060038D8 RID: 14552 RVA: 0x005EFB55 File Offset: 0x005EDD55
			public int TargetTimeRate { get; private set; }

			// Token: 0x060038D9 RID: 14553 RVA: 0x005EFB5E File Offset: 0x005EDD5E
			public ModifyTimeRate()
			{
				this._powerNameKey = "CreativePowers.ModifyTimeRate";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.ModifyTime;
			}

			// Token: 0x060038DA RID: 14554 RVA: 0x005EFB7C File Offset: 0x005EDD7C
			public override void Reset()
			{
				this._sliderCurrentValueCache = 0f;
				this.TargetTimeRate = 1;
			}

			// Token: 0x060038DB RID: 14555 RVA: 0x005EFB90 File Offset: 0x005EDD90
			internal override void UpdateInfoFromSliderValueCache()
			{
				this.TargetTimeRate = (int)Math.Round((double)Utils.Remap(this._sliderCurrentValueCache, 0f, 1f, 1f, 24f, true));
			}

			// Token: 0x060038DC RID: 14556 RVA: 0x005EFBC0 File Offset: 0x005EDDC0
			public override UIElement ProvideSlider()
			{
				UIVerticalSlider uiverticalSlider = CreativePowersHelper.CreateSlider(new Func<float>(base.GetSliderValue), new Action<float>(base.SetValueKeyboard), new Action(base.SetValueGamepad));
				uiverticalSlider.OnUpdate += this.UpdateSliderAndShowMultiplierMouseOver;
				UIPanel uipanel = new UIPanel();
				uipanel.Width = new StyleDimension(87f, 0f);
				uipanel.Height = new StyleDimension(180f, 0f);
				uipanel.HAlign = 0f;
				uipanel.VAlign = 0.5f;
				uipanel.Append(uiverticalSlider);
				uipanel.OnUpdate += CreativePowersHelper.UpdateUseMouseInterface;
				UIText uitext = new UIText("x24", 1f, false)
				{
					HAlign = 1f,
					VAlign = 0f
				};
				uitext.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext.OnMouseOver += this.Button_OnMouseOver;
				uitext.OnMouseOut += this.Button_OnMouseOut;
				uitext.OnLeftClick += this.topText_OnClick;
				uipanel.Append(uitext);
				UIText uitext2 = new UIText("x12", 1f, false)
				{
					HAlign = 1f,
					VAlign = 0.5f
				};
				uitext2.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext2.OnMouseOver += this.Button_OnMouseOver;
				uitext2.OnMouseOut += this.Button_OnMouseOut;
				uitext2.OnLeftClick += this.middleText_OnClick;
				uipanel.Append(uitext2);
				UIText uitext3 = new UIText("x1", 1f, false)
				{
					HAlign = 1f,
					VAlign = 1f
				};
				uitext3.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext3.OnMouseOver += this.Button_OnMouseOver;
				uitext3.OnMouseOut += this.Button_OnMouseOut;
				uitext3.OnLeftClick += this.bottomText_OnClick;
				uipanel.Append(uitext3);
				return uipanel;
			}

			// Token: 0x060038DD RID: 14557 RVA: 0x005EFDC9 File Offset: 0x005EDFC9
			private void bottomText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x060038DE RID: 14558 RVA: 0x005EFDEB File Offset: 0x005EDFEB
			private void middleText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0.5f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x060038DF RID: 14559 RVA: 0x005EFE0D File Offset: 0x005EE00D
			private void topText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(1f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x060038E0 RID: 14560 RVA: 0x005EFE30 File Offset: 0x005EE030
			private void Button_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Color.Black;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x060038E1 RID: 14561 RVA: 0x005EFE68 File Offset: 0x005EE068
			private void Button_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Main.OurFavoriteColor;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x060038E2 RID: 14562 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x060038E3 RID: 14563 RVA: 0x005EFE9F File Offset: 0x005EE09F
			public void Save(BinaryWriter writer)
			{
				writer.Write(this._sliderCurrentValueCache);
			}

			// Token: 0x060038E4 RID: 14564 RVA: 0x005EFEAD File Offset: 0x005EE0AD
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				this._sliderCurrentValueCache = reader.ReadSingle();
				this.UpdateInfoFromSliderValueCache();
			}

			// Token: 0x060038E5 RID: 14565 RVA: 0x005EFEC1 File Offset: 0x005EE0C1
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadSingle();
			}

			// Token: 0x060038E6 RID: 14566 RVA: 0x005EFECC File Offset: 0x005EE0CC
			private void UpdateMouseOverNoItemText(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					Main.instance.MouseTextNoOverride(string.Empty, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x060038E7 RID: 14567 RVA: 0x005EFEF8 File Offset: 0x005EE0F8
			private void UpdateSliderAndShowMultiplierMouseOver(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string cursorText = "x" + this.TargetTimeRate.ToString();
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref cursorText);
					Main.instance.MouseTextNoOverride(cursorText, 0, 0, -1, -1, -1, -1, 0);
				}
			}
		}

		// Token: 0x02000701 RID: 1793
		public class DifficultySliderPower : CreativePowers.ASharedSliderPower, IPersistentPerWorldContent
		{
			// Token: 0x1700047F RID: 1151
			// (get) Token: 0x060038E8 RID: 14568 RVA: 0x005EFF40 File Offset: 0x005EE140
			// (set) Token: 0x060038E9 RID: 14569 RVA: 0x005EFF48 File Offset: 0x005EE148
			public float StrengthMultiplierToGiveNPCs { get; private set; }

			// Token: 0x060038EA RID: 14570 RVA: 0x005EFF51 File Offset: 0x005EE151
			public DifficultySliderPower()
			{
				this._powerNameKey = "CreativePowers.DifficultySlider";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.EnemyStrengthSlider;
			}

			// Token: 0x060038EB RID: 14571 RVA: 0x005EFF6F File Offset: 0x005EE16F
			public override void Reset()
			{
				this._sliderCurrentValueCache = 0f;
				this.UpdateInfoFromSliderValueCache();
			}

			// Token: 0x060038EC RID: 14572 RVA: 0x005EFF84 File Offset: 0x005EE184
			internal override void UpdateInfoFromSliderValueCache()
			{
				if (this._sliderCurrentValueCache <= 0.33f)
				{
					this.StrengthMultiplierToGiveNPCs = Utils.Remap(this._sliderCurrentValueCache, 0f, 0.33f, 0.5f, 1f, true);
				}
				else
				{
					this.StrengthMultiplierToGiveNPCs = Utils.Remap(this._sliderCurrentValueCache, 0.33f, 1f, 1f, 3f, true);
				}
				float strengthMultiplierToGiveNPCs = (float)Math.Round((double)(this.StrengthMultiplierToGiveNPCs * 20f)) / 20f;
				this.StrengthMultiplierToGiveNPCs = strengthMultiplierToGiveNPCs;
			}

			// Token: 0x060038ED RID: 14573 RVA: 0x005F0010 File Offset: 0x005EE210
			public override UIElement ProvideSlider()
			{
				UIVerticalSlider uiverticalSlider = CreativePowersHelper.CreateSlider(new Func<float>(base.GetSliderValue), new Action<float>(base.SetValueKeyboard), new Action(base.SetValueGamepad));
				UIPanel uipanel = new UIPanel();
				uipanel.Width = new StyleDimension(82f, 0f);
				uipanel.Height = new StyleDimension(180f, 0f);
				uipanel.HAlign = 0f;
				uipanel.VAlign = 0.5f;
				uipanel.Append(uiverticalSlider);
				uipanel.OnUpdate += CreativePowersHelper.UpdateUseMouseInterface;
				uiverticalSlider.OnUpdate += this.UpdateSliderColorAndShowMultiplierMouseOver;
				CreativePowers.DifficultySliderPower.AddIndication(uipanel, 0f, "x3", "Images/UI/WorldCreation/IconDifficultyMaster", new UIElement.ElementEvent(this.MouseOver_Master), new UIElement.MouseEvent(this.Click_Master));
				CreativePowers.DifficultySliderPower.AddIndication(uipanel, 0.33333334f, "x2", "Images/UI/WorldCreation/IconDifficultyExpert", new UIElement.ElementEvent(this.MouseOver_Expert), new UIElement.MouseEvent(this.Click_Expert));
				CreativePowers.DifficultySliderPower.AddIndication(uipanel, 0.6666667f, "x1", "Images/UI/WorldCreation/IconDifficultyNormal", new UIElement.ElementEvent(this.MouseOver_Normal), new UIElement.MouseEvent(this.Click_Normal));
				CreativePowers.DifficultySliderPower.AddIndication(uipanel, 1f, "x0.5", "Images/UI/WorldCreation/IconDifficultyCreative", new UIElement.ElementEvent(this.MouseOver_Journey), new UIElement.MouseEvent(this.Click_Journey));
				return uipanel;
			}

			// Token: 0x060038EE RID: 14574 RVA: 0x005EFE0D File Offset: 0x005EE00D
			private void Click_Master(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(1f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x060038EF RID: 14575 RVA: 0x005F016B File Offset: 0x005EE36B
			private void Click_Expert(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0.66f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x060038F0 RID: 14576 RVA: 0x005F018D File Offset: 0x005EE38D
			private void Click_Normal(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0.33f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x060038F1 RID: 14577 RVA: 0x005EFDC9 File Offset: 0x005EDFC9
			private void Click_Journey(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x060038F2 RID: 14578 RVA: 0x005F01B0 File Offset: 0x005EE3B0
			private static void AddIndication(UIPanel panel, float yAnchor, string indicationText, string iconImagePath, UIElement.ElementEvent updateEvent, UIElement.MouseEvent clickEvent)
			{
				UIImage uiimage = new UIImage(Main.Assets.Request<Texture2D>(iconImagePath, 1))
				{
					HAlign = 1f,
					VAlign = yAnchor,
					Left = new StyleDimension(4f, 0f),
					Top = new StyleDimension(2f, 0f),
					RemoveFloatingPointsFromDrawPosition = true
				};
				uiimage.OnMouseOut += CreativePowers.DifficultySliderPower.Button_OnMouseOut;
				uiimage.OnMouseOver += CreativePowers.DifficultySliderPower.Button_OnMouseOver;
				if (updateEvent != null)
				{
					uiimage.OnUpdate += updateEvent;
				}
				if (clickEvent != null)
				{
					uiimage.OnLeftClick += clickEvent;
				}
				panel.Append(uiimage);
			}

			// Token: 0x060038F3 RID: 14579 RVA: 0x005F0255 File Offset: 0x005EE455
			private static void Button_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x060038F4 RID: 14580 RVA: 0x005F0255 File Offset: 0x005EE455
			private static void Button_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x060038F5 RID: 14581 RVA: 0x005F026C File Offset: 0x005EE46C
			private void MouseOver_Journey(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue("UI.Creative");
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x060038F6 RID: 14582 RVA: 0x005F02A0 File Offset: 0x005EE4A0
			private void MouseOver_Normal(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue("UI.Normal");
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x060038F7 RID: 14583 RVA: 0x005F02D4 File Offset: 0x005EE4D4
			private void MouseOver_Expert(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue("UI.Expert");
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x060038F8 RID: 14584 RVA: 0x005F0308 File Offset: 0x005EE508
			private void MouseOver_Master(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue("UI.Master");
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x060038F9 RID: 14585 RVA: 0x005F033C File Offset: 0x005EE53C
			private void UpdateSliderColorAndShowMultiplierMouseOver(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string cursorText = "x" + this.StrengthMultiplierToGiveNPCs.ToString("F2");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref cursorText);
					Main.instance.MouseTextNoOverride(cursorText, 0, 0, -1, -1, -1, -1, 0);
				}
				UIVerticalSlider uiverticalSlider = affectedElement as UIVerticalSlider;
				if (uiverticalSlider == null)
				{
					return;
				}
				uiverticalSlider.EmptyColor = Color.Black;
				Color filledColor;
				if (Main.masterMode)
				{
					filledColor = Main.hcColor;
				}
				else if (Main.expertMode)
				{
					filledColor = Main.mcColor;
				}
				else if (this.StrengthMultiplierToGiveNPCs < 1f)
				{
					filledColor = Main.creativeModeColor;
				}
				else
				{
					filledColor = Color.White;
				}
				uiverticalSlider.FilledColor = filledColor;
			}

			// Token: 0x060038FA RID: 14586 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x060038FB RID: 14587 RVA: 0x005EFE9F File Offset: 0x005EE09F
			public void Save(BinaryWriter writer)
			{
				writer.Write(this._sliderCurrentValueCache);
			}

			// Token: 0x060038FC RID: 14588 RVA: 0x005EFEAD File Offset: 0x005EE0AD
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				this._sliderCurrentValueCache = reader.ReadSingle();
				this.UpdateInfoFromSliderValueCache();
			}

			// Token: 0x060038FD RID: 14589 RVA: 0x005EFEC1 File Offset: 0x005EE0C1
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadSingle();
			}
		}

		// Token: 0x02000702 RID: 1794
		public class ModifyWindDirectionAndStrength : CreativePowers.ASharedSliderPower
		{
			// Token: 0x060038FE RID: 14590 RVA: 0x005F03DF File Offset: 0x005EE5DF
			public ModifyWindDirectionAndStrength()
			{
				this._powerNameKey = "CreativePowers.ModifyWindDirectionAndStrength";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.WindDirection;
				this._syncToJoiningPlayers = false;
			}

			// Token: 0x060038FF RID: 14591 RVA: 0x005F0404 File Offset: 0x005EE604
			internal override void UpdateInfoFromSliderValueCache()
			{
				Main.windSpeedCurrent = (Main.windSpeedTarget = MathHelper.Lerp(-0.8f, 0.8f, this._sliderCurrentValueCache));
			}

			// Token: 0x06003900 RID: 14592 RVA: 0x005F0426 File Offset: 0x005EE626
			internal override float GetSliderValueInner()
			{
				return Utils.GetLerpValue(-0.8f, 0.8f, Main.windSpeedTarget, false);
			}

			// Token: 0x06003901 RID: 14593 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06003902 RID: 14594 RVA: 0x005F0440 File Offset: 0x005EE640
			public override UIElement ProvideSlider()
			{
				UIVerticalSlider uiverticalSlider = CreativePowersHelper.CreateSlider(new Func<float>(base.GetSliderValue), new Action<float>(base.SetValueKeyboard), new Action(base.SetValueGamepad));
				uiverticalSlider.OnUpdate += this.UpdateSliderAndShowMultiplierMouseOver;
				UIPanel uipanel = new UIPanel();
				uipanel.Width = new StyleDimension(132f, 0f);
				uipanel.Height = new StyleDimension(180f, 0f);
				uipanel.HAlign = 0f;
				uipanel.VAlign = 0.5f;
				uipanel.Append(uiverticalSlider);
				uipanel.OnUpdate += CreativePowersHelper.UpdateUseMouseInterface;
				UIText uitext = new UIText(Language.GetText("CreativePowers.WindWest"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 0f
				};
				uitext.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext.OnMouseOut += this.Button_OnMouseOut;
				uitext.OnMouseOver += this.Button_OnMouseOver;
				uitext.OnLeftClick += this.topText_OnClick;
				uipanel.Append(uitext);
				UIText uitext2 = new UIText(Language.GetText("CreativePowers.WindEast"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 1f
				};
				uitext2.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext2.OnMouseOut += this.Button_OnMouseOut;
				uitext2.OnMouseOver += this.Button_OnMouseOver;
				uitext2.OnLeftClick += this.bottomText_OnClick;
				uipanel.Append(uitext2);
				UIText uitext3 = new UIText(Language.GetText("CreativePowers.WindNone"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 0.5f
				};
				uitext3.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext3.OnMouseOut += this.Button_OnMouseOut;
				uitext3.OnMouseOver += this.Button_OnMouseOver;
				uitext3.OnLeftClick += this.middleText_OnClick;
				uipanel.Append(uitext3);
				return uipanel;
			}

			// Token: 0x06003903 RID: 14595 RVA: 0x005EFE0D File Offset: 0x005EE00D
			private void topText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(1f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06003904 RID: 14596 RVA: 0x005EFDC9 File Offset: 0x005EDFC9
			private void bottomText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06003905 RID: 14597 RVA: 0x005EFDEB File Offset: 0x005EDFEB
			private void middleText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0.5f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06003906 RID: 14598 RVA: 0x005F0658 File Offset: 0x005EE858
			private void Button_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Color.Black;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06003907 RID: 14599 RVA: 0x005F0690 File Offset: 0x005EE890
			private void Button_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Main.OurFavoriteColor;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06003908 RID: 14600 RVA: 0x005F06C8 File Offset: 0x005EE8C8
			private void UpdateMouseOverNoItemText(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					Main.instance.MouseTextNoOverride(string.Empty, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x06003909 RID: 14601 RVA: 0x005F06F4 File Offset: 0x005EE8F4
			private void UpdateSliderAndShowMultiplierMouseOver(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					int num = (int)(Main.windSpeedCurrent * 50f);
					string text = "";
					if (num < 0)
					{
						text += Language.GetTextValue("GameUI.EastWind", Math.Abs(num));
					}
					else if (num > 0)
					{
						text += Language.GetTextValue("GameUI.WestWind", num);
					}
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref text);
					Main.instance.MouseTextNoOverride(text, 0, 0, -1, -1, -1, -1, 0);
				}
			}
		}

		// Token: 0x02000703 RID: 1795
		public class ModifyRainPower : CreativePowers.ASharedSliderPower
		{
			// Token: 0x0600390A RID: 14602 RVA: 0x005F0773 File Offset: 0x005EE973
			public ModifyRainPower()
			{
				this._powerNameKey = "CreativePowers.ModifyRainPower";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.RainStrength;
				this._syncToJoiningPlayers = false;
			}

			// Token: 0x0600390B RID: 14603 RVA: 0x005F0798 File Offset: 0x005EE998
			internal override void UpdateInfoFromSliderValueCache()
			{
				if (this._sliderCurrentValueCache == 0f)
				{
					Main.StopRain(true);
					return;
				}
				Main.StartRain(true, new float?(this._sliderCurrentValueCache), false);
			}

			// Token: 0x0600390C RID: 14604 RVA: 0x005F07C0 File Offset: 0x005EE9C0
			internal override float GetSliderValueInner()
			{
				return Main.cloudAlpha;
			}

			// Token: 0x0600390D RID: 14605 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x0600390E RID: 14606 RVA: 0x005F07C8 File Offset: 0x005EE9C8
			public override UIElement ProvideSlider()
			{
				UIVerticalSlider uiverticalSlider = CreativePowersHelper.CreateSlider(new Func<float>(base.GetSliderValue), new Action<float>(base.SetValueKeyboard), new Action(base.SetValueGamepad));
				uiverticalSlider.OnUpdate += this.UpdateSliderAndShowMultiplierMouseOver;
				UIPanel uipanel = new UIPanel();
				uipanel.Width = new StyleDimension(132f, 0f);
				uipanel.Height = new StyleDimension(180f, 0f);
				uipanel.HAlign = 0f;
				uipanel.VAlign = 0.5f;
				uipanel.Append(uiverticalSlider);
				uipanel.OnUpdate += CreativePowersHelper.UpdateUseMouseInterface;
				UIText uitext = new UIText(Language.GetText("CreativePowers.WeatherMonsoon"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 0f
				};
				uitext.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext.OnMouseOut += this.Button_OnMouseOut;
				uitext.OnMouseOver += this.Button_OnMouseOver;
				uitext.OnLeftClick += this.topText_OnClick;
				uipanel.Append(uitext);
				UIText uitext2 = new UIText(Language.GetText("CreativePowers.WeatherClearSky"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 1f
				};
				uitext2.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext2.OnMouseOut += this.Button_OnMouseOut;
				uitext2.OnMouseOver += this.Button_OnMouseOver;
				uitext2.OnLeftClick += this.bottomText_OnClick;
				uipanel.Append(uitext2);
				UIText uitext3 = new UIText(Language.GetText("CreativePowers.WeatherDrizzle"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 0.5f
				};
				uitext3.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext3.OnMouseOut += this.Button_OnMouseOut;
				uitext3.OnMouseOver += this.Button_OnMouseOver;
				uitext3.OnLeftClick += this.middleText_OnClick;
				uipanel.Append(uitext3);
				return uipanel;
			}

			// Token: 0x0600390F RID: 14607 RVA: 0x005EFE0D File Offset: 0x005EE00D
			private void topText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(1f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06003910 RID: 14608 RVA: 0x005EFDEB File Offset: 0x005EDFEB
			private void middleText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0.5f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06003911 RID: 14609 RVA: 0x005EFDC9 File Offset: 0x005EDFC9
			private void bottomText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06003912 RID: 14610 RVA: 0x005F09E0 File Offset: 0x005EEBE0
			private void Button_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Color.Black;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06003913 RID: 14611 RVA: 0x005F0A18 File Offset: 0x005EEC18
			private void Button_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Main.OurFavoriteColor;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06003914 RID: 14612 RVA: 0x005F0A50 File Offset: 0x005EEC50
			private void UpdateMouseOverNoItemText(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					Main.instance.MouseTextNoOverride(string.Empty, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x06003915 RID: 14613 RVA: 0x005F0A7C File Offset: 0x005EEC7C
			private void UpdateSliderAndShowMultiplierMouseOver(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string cursorText = Main.maxRaining.ToString("P0");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref cursorText);
					Main.instance.MouseTextNoOverride(cursorText, 0, 0, -1, -1, -1, -1, 0);
				}
			}
		}

		// Token: 0x02000704 RID: 1796
		public class FreezeTime : CreativePowers.ASharedTogglePower, IPersistentPerWorldContent
		{
			// Token: 0x06003916 RID: 14614 RVA: 0x005F0ABB File Offset: 0x005EECBB
			internal override void CustomizeButton(UIElement button)
			{
				button.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.FreezeTime));
			}

			// Token: 0x06003917 RID: 14615 RVA: 0x005F0ACD File Offset: 0x005EECCD
			internal override string GetButtonTextKey()
			{
				return "CreativePowers.FreezeTime";
			}

			// Token: 0x06003918 RID: 14616 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06003919 RID: 14617 RVA: 0x005F0AD4 File Offset: 0x005EECD4
			public void Save(BinaryWriter writer)
			{
				writer.Write(base.Enabled);
			}

			// Token: 0x0600391A RID: 14618 RVA: 0x005F0AE4 File Offset: 0x005EECE4
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool powerInfo = reader.ReadBoolean();
				base.SetPowerInfo(powerInfo);
			}

			// Token: 0x0600391B RID: 14619 RVA: 0x005F0AFF File Offset: 0x005EECFF
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadBoolean();
			}
		}

		// Token: 0x02000705 RID: 1797
		public class FreezeWindDirectionAndStrength : CreativePowers.ASharedTogglePower, IPersistentPerWorldContent
		{
			// Token: 0x0600391D RID: 14621 RVA: 0x005F0B10 File Offset: 0x005EED10
			internal override void CustomizeButton(UIElement button)
			{
				button.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.WindFreeze));
			}

			// Token: 0x0600391E RID: 14622 RVA: 0x005F0B22 File Offset: 0x005EED22
			internal override string GetButtonTextKey()
			{
				return "CreativePowers.FreezeWindDirectionAndStrength";
			}

			// Token: 0x0600391F RID: 14623 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06003920 RID: 14624 RVA: 0x005F0AD4 File Offset: 0x005EECD4
			public void Save(BinaryWriter writer)
			{
				writer.Write(base.Enabled);
			}

			// Token: 0x06003921 RID: 14625 RVA: 0x005F0B2C File Offset: 0x005EED2C
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool powerInfo = reader.ReadBoolean();
				base.SetPowerInfo(powerInfo);
			}

			// Token: 0x06003922 RID: 14626 RVA: 0x005F0AFF File Offset: 0x005EECFF
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadBoolean();
			}
		}

		// Token: 0x02000706 RID: 1798
		public class FreezeRainPower : CreativePowers.ASharedTogglePower, IPersistentPerWorldContent
		{
			// Token: 0x06003924 RID: 14628 RVA: 0x005F0B47 File Offset: 0x005EED47
			internal override void CustomizeButton(UIElement button)
			{
				button.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.RainFreeze));
			}

			// Token: 0x06003925 RID: 14629 RVA: 0x005F0B59 File Offset: 0x005EED59
			internal override string GetButtonTextKey()
			{
				return "CreativePowers.FreezeRainPower";
			}

			// Token: 0x06003926 RID: 14630 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06003927 RID: 14631 RVA: 0x005F0AD4 File Offset: 0x005EECD4
			public void Save(BinaryWriter writer)
			{
				writer.Write(base.Enabled);
			}

			// Token: 0x06003928 RID: 14632 RVA: 0x005F0B60 File Offset: 0x005EED60
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool powerInfo = reader.ReadBoolean();
				base.SetPowerInfo(powerInfo);
			}

			// Token: 0x06003929 RID: 14633 RVA: 0x005F0AFF File Offset: 0x005EECFF
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadBoolean();
			}
		}

		// Token: 0x02000707 RID: 1799
		public class StopBiomeSpreadPower : CreativePowers.ASharedTogglePower, IPersistentPerWorldContent
		{
			// Token: 0x0600392B RID: 14635 RVA: 0x005F0B7B File Offset: 0x005EED7B
			internal override void CustomizeButton(UIElement button)
			{
				button.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.StopBiomeSpread));
			}

			// Token: 0x0600392C RID: 14636 RVA: 0x005F0B8D File Offset: 0x005EED8D
			internal override string GetButtonTextKey()
			{
				return "CreativePowers.StopBiomeSpread";
			}

			// Token: 0x0600392D RID: 14637 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x0600392E RID: 14638 RVA: 0x005F0AD4 File Offset: 0x005EECD4
			public void Save(BinaryWriter writer)
			{
				writer.Write(base.Enabled);
			}

			// Token: 0x0600392F RID: 14639 RVA: 0x005F0B94 File Offset: 0x005EED94
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool powerInfo = reader.ReadBoolean();
				base.SetPowerInfo(powerInfo);
			}

			// Token: 0x06003930 RID: 14640 RVA: 0x005F0AFF File Offset: 0x005EECFF
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadBoolean();
			}
		}

		// Token: 0x02000708 RID: 1800
		public class SpawnRateSliderPerPlayerPower : CreativePowers.APerPlayerSliderPower, IPersistentPerPlayerContent
		{
			// Token: 0x17000480 RID: 1152
			// (get) Token: 0x06003932 RID: 14642 RVA: 0x005F0BAF File Offset: 0x005EEDAF
			// (set) Token: 0x06003933 RID: 14643 RVA: 0x005F0BB7 File Offset: 0x005EEDB7
			public float StrengthMultiplierToGiveNPCs { get; private set; }

			// Token: 0x06003934 RID: 14644 RVA: 0x005F0BC0 File Offset: 0x005EEDC0
			public SpawnRateSliderPerPlayerPower()
			{
				this._powerNameKey = "CreativePowers.NPCSpawnRateSlider";
				this._sliderDefaultValue = 0.5f;
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.EnemySpawnRate;
			}

			// Token: 0x06003935 RID: 14645 RVA: 0x005F0BE9 File Offset: 0x005EEDE9
			public bool GetShouldDisableSpawnsFor(int playerIndex)
			{
				if (!this._cachePerPlayer.IndexInRange(playerIndex))
				{
					return false;
				}
				if (playerIndex == Main.myPlayer)
				{
					return this._sliderCurrentValueCache == 0f;
				}
				return this._cachePerPlayer[playerIndex] == 0f;
			}

			// Token: 0x06003936 RID: 14646 RVA: 0x0000B7AA File Offset: 0x000099AA
			internal override void UpdateInfoFromSliderValueCache()
			{
			}

			// Token: 0x06003937 RID: 14647 RVA: 0x005F0C20 File Offset: 0x005EEE20
			public override float RemapSliderValueToPowerValue(float sliderValue)
			{
				if (sliderValue < 0.5f)
				{
					return Utils.Remap(sliderValue, 0f, 0.5f, 0.1f, 1f, true);
				}
				return Utils.Remap(sliderValue, 0.5f, 1f, 1f, 10f, true);
			}

			// Token: 0x06003938 RID: 14648 RVA: 0x005F0C6C File Offset: 0x005EEE6C
			public override UIElement ProvideSlider()
			{
				UIVerticalSlider uiverticalSlider = CreativePowersHelper.CreateSlider(new Func<float>(base.GetSliderValue), new Action<float>(base.SetValueKeyboard), new Action(base.SetValueGamepad));
				uiverticalSlider.OnUpdate += this.UpdateSliderAndShowMultiplierMouseOver;
				UIPanel uipanel = new UIPanel();
				uipanel.Width = new StyleDimension(77f, 0f);
				uipanel.Height = new StyleDimension(180f, 0f);
				uipanel.HAlign = 0f;
				uipanel.VAlign = 0.5f;
				uipanel.Append(uiverticalSlider);
				uipanel.OnUpdate += CreativePowersHelper.UpdateUseMouseInterface;
				UIText uitext = new UIText("x10", 1f, false)
				{
					HAlign = 1f,
					VAlign = 0f
				};
				uitext.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext.OnMouseOut += this.Button_OnMouseOut;
				uitext.OnMouseOver += this.Button_OnMouseOver;
				uitext.OnLeftClick += this.topText_OnClick;
				uipanel.Append(uitext);
				UIText uitext2 = new UIText("x1", 1f, false)
				{
					HAlign = 1f,
					VAlign = 0.5f
				};
				uitext2.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext2.OnMouseOut += this.Button_OnMouseOut;
				uitext2.OnMouseOver += this.Button_OnMouseOver;
				uitext2.OnLeftClick += this.middleText_OnClick;
				uipanel.Append(uitext2);
				UIText uitext3 = new UIText("x0", 1f, false)
				{
					HAlign = 1f,
					VAlign = 1f
				};
				uitext3.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext3.OnMouseOut += this.Button_OnMouseOut;
				uitext3.OnMouseOver += this.Button_OnMouseOver;
				uitext3.OnLeftClick += this.bottomText_OnClick;
				uipanel.Append(uitext3);
				return uipanel;
			}

			// Token: 0x06003939 RID: 14649 RVA: 0x005F0E78 File Offset: 0x005EF078
			private void Button_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Color.Black;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x0600393A RID: 14650 RVA: 0x005F0EB0 File Offset: 0x005EF0B0
			private void Button_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Main.OurFavoriteColor;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x0600393B RID: 14651 RVA: 0x005F0EE7 File Offset: 0x005EF0E7
			private void topText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboard(1f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x0600393C RID: 14652 RVA: 0x005F0F09 File Offset: 0x005EF109
			private void middleText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboard(0.5f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x0600393D RID: 14653 RVA: 0x005F0F2B File Offset: 0x005EF12B
			private void bottomText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboard(0f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x0600393E RID: 14654 RVA: 0x005F0F50 File Offset: 0x005EF150
			private void UpdateMouseOverNoItemText(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					Main.instance.MouseTextNoOverride(string.Empty, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x0600393F RID: 14655 RVA: 0x005F0F7C File Offset: 0x005EF17C
			private void UpdateSliderAndShowMultiplierMouseOver(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string cursorText = "x" + this.RemapSliderValueToPowerValue(base.GetSliderValue()).ToString("F2");
					if (this.GetShouldDisableSpawnsFor(Main.myPlayer))
					{
						cursorText = Language.GetTextValue(this._powerNameKey + "EnemySpawnsDisabled");
					}
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref cursorText);
					Main.instance.MouseTextNoOverride(cursorText, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x06003940 RID: 14656 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06003941 RID: 14657 RVA: 0x005F0FF4 File Offset: 0x005EF1F4
			public void Save(Player player, BinaryWriter writer)
			{
				float sliderCurrentValueCache = this._sliderCurrentValueCache;
				writer.Write(sliderCurrentValueCache);
			}

			// Token: 0x06003942 RID: 14658 RVA: 0x005F100F File Offset: 0x005EF20F
			public void ResetDataForNewPlayer(Player player)
			{
				player.savedPerPlayerFieldsThatArentInThePlayerClass.spawnRatePowerSliderValue = this._sliderDefaultValue;
			}

			// Token: 0x06003943 RID: 14659 RVA: 0x005F1024 File Offset: 0x005EF224
			public void Load(Player player, BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				float spawnRatePowerSliderValue = reader.ReadSingle();
				player.savedPerPlayerFieldsThatArentInThePlayerClass.spawnRatePowerSliderValue = spawnRatePowerSliderValue;
			}

			// Token: 0x06003944 RID: 14660 RVA: 0x005F1044 File Offset: 0x005EF244
			public void ApplyLoadedDataToOutOfPlayerFields(Player player)
			{
				base.PushChangeAndSetSlider(player.savedPerPlayerFieldsThatArentInThePlayerClass.spawnRatePowerSliderValue);
			}
		}
	}
}
