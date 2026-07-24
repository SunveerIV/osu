// // Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// // See the LICENCE file in the repository root for full licence text.
//
// using System.Collections.Generic;
// using osu.Framework.Graphics.UserInterface;
// using osu.Game.Graphics.UserInterface;
// using osu.Game.Localisation;
// using osu.Game.Resources.Localisation.Web;
// using osu.Game.Screens.Play;
//
// namespace osu.Game.Users
// {
//     public static class UserPanelContextMenu
//     {
//         public static MenuItem[] ContextMenuItems()
//         {
//             List<MenuItem> items = new List<MenuItem>
//             {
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
//
//     }
// }
