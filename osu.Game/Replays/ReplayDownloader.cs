// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Bindables;
using osu.Game.Online;
using osu.Game.Scoring;

namespace osu.Game.Replays
{
    public class ReplayDownloader
    {
        private readonly Bindable<ScoreInfo?> Score = new Bindable<ScoreInfo?>();

        private readonly Bindable<DownloadState> State = new Bindable<DownloadState>();

        /*public DownloadState DownloadState
        {
            get
            {
                return null;
            }
        }*/

        public ReplayDownloader(ScoreInfo? score, ScoreModelDownloader? scoreDownloader)
        {

        }
    }
}
