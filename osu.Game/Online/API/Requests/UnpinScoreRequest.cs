// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Net.Http;
using osu.Framework.IO.Network;

namespace osu.Game.Online.API.Requests
{
    public class UnpinScoreRequest : APIRequest
    {
        private readonly long onlineID;

        public UnpinScoreRequest(long onlineID)
        {
            this.onlineID = onlineID;
        }

        protected override WebRequest CreateWebRequest()
        {
            var req = base.CreateWebRequest();
            req.Method = HttpMethod.Delete;
            return req;
        }

        protected override string Target => $@"score-pins/{onlineID}";
    }
}
