// // Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// // See the LICENCE file in the repository root for full licence text.
//
// using System.Collections.Generic;
// using osu.Framework.Graphics.Cursor;
// using osu.Framework.Graphics.UserInterface;
// using osu.Game.Graphics.UserInterface;
// using osu.Game.Localisation;
// using osu.Game.Online.Chat;
// using osu.Game.Resources.Localisation.Web;
// using osu.Game.Screens.Play;
// using osu.Game.Users;
//
// namespace osu.Game.Overlays.Chat.ChannelList
// {
//     public partial class UserChannelListItem : ChannelListItem, IHasContextMenu
//     {
//
//
//         public UserChannelListItem(Channel channel)
//             : base(channel)
//         {
//         }
//
//         public MenuItem[] ContextMenuItems
//         {
//             get
//             {
//                 List<MenuItem> items = new List<MenuItem>
//                 {
//                     new OsuMenuItem(ContextMenuStrings.ViewProfile, MenuItemType.Highlighted, ViewProfile)
//                 };
//
//                 if (User.Equals(api.LocalUser.Value))
//                     return items.ToArray();
//
//                 items.Add(new OsuMenuItem(UsersStrings.CardSendMessage, MenuItemType.Standard, () =>
//                 {
//                     channelManager?.OpenPrivateChannel(User);
//                     chatOverlay?.Show();
//                 }));
//
//                 items.Add(!isUserBlocked()
//                     ? new OsuMenuItem(UsersStrings.BlocksButtonBlock, MenuItemType.Destructive, () => dialogOverlay?.Push(ConfirmBlockActionDialog.Block(User)))
//                     : new OsuMenuItem(UsersStrings.BlocksButtonUnblock, MenuItemType.Standard, () => dialogOverlay?.Push(ConfirmBlockActionDialog.Unblock(User))));
//
//                 if (isUserOnline())
//                 {
//                     items.Add(new OsuMenuItem(ContextMenuStrings.SpectatePlayer, MenuItemType.Standard, () =>
//                     {
//                         if (isUserOnline())
//                             performer?.PerformFromScreen(s => s.Push(new SoloSpectatorScreen(User)));
//                     }));
//
//                     if (canInviteUser())
//                     {
//                         items.Add(new OsuMenuItem(ContextMenuStrings.InvitePlayer, MenuItemType.Standard, () =>
//                         {
//                             if (canInviteUser())
//                                 multiplayerClient!.InvitePlayer(User.Id);
//                         }));
//                     }
//
//                     if (canDuelUser())
//                     {
//                         items.Add(new OsuMenuItem(ContextMenuStrings.DuelPlayer, MenuItemType.Standard, () =>
//                         {
//                             if (canDuelUser())
//                                 queueController?.IssueDuel(queueController.SelectedPool.Value!, User.Id);
//                         }));
//                     }
//                 }
//
//                 return items.ToArray();
//
//                 bool isUserOnline() => metadataClient?.GetPresence(User.OnlineID) != null;
//                 bool canInviteUser() => isUserOnline() && multiplayerClient?.Room?.Users.All(u => u.UserID != User.Id) == true && multiplayerClient?.Room?.Settings.MatchType.IsMatchmakingType() != true;
//                 bool isUserBlocked() => api.LocalUserState.Blocks.Any(b => b.TargetID == User.OnlineID);
//                 bool canDuelUser() => isUserOnline() && queueController?.SelectedPool.Value != null && multiplayerClient?.Room?.Settings.MatchType.IsMatchmakingType() != true;
//             }
//         }
//     }
// }
