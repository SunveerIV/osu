// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using osu.Framework.Allocation;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.UserInterface;
using osu.Game.Beatmaps;
using osu.Game.Graphics.UserInterface;
using osu.Game.Localisation;
using osu.Game.Online.API;
using osu.Game.Online.API.Requests;
using osu.Game.Online.API.Requests.Responses;
using osu.Game.Overlays.Profile.Sections.Ranks;
using osu.Game.Rulesets;
using osu.Game.Scoring;

namespace osu.Game.Overlays.Profile.Sections.Recent
{
    public partial class ScoreItemContainer : ProfileItemContainer, IHasContextMenu
    {
        private SoloScoreInfo score;
        private RulesetStore rulesets;

        [Resolved]
        private OsuGame osuGame { get; set; } = null!;

        [Resolved]
        private IAPIProvider api { get; set; } = null!;

        public ScoreItemContainer(SoloScoreInfo score)
        {
            this.score = score;
        }

        [BackgroundDependencyLoader]
        private void load(RulesetStore rulesets)
        {
            this.rulesets = rulesets;
        }

        public MenuItem[] ContextMenuItems
        {
            get
            {
                List<MenuItem> items = new List<MenuItem>();

                items.Add(new OsuMenuItem(ContextMenuStrings.ViewDetails, MenuItemType.Highlighted, () =>
                {
                    Console.WriteLine("button pressed");
                    Console.WriteLine($"beatmap:  {score.Beatmap}");
                    Console.WriteLine($"score: {score}");
                    var req = new GetBeatmapRequest(score.Beatmap?.OnlineID ?? -1);
                    req.Success += s =>
                    {

                        var req2 = new DownloadReplayRequest(score);
                        req2.Success += r =>
                        {
                            Console.WriteLine("attempting to present score");
                            osuGame.PresentScore(score.ToScoreInfo(rulesets));
                            api.Queue(req2);
                        };
                    };
                    api.Queue(req);
                }));

                return items.ToArray();
            }
        }
    }
}
