using System;
using System.Collections.Generic;
using System.Text;

namespace TryAndLearn
{
    internal class YoutupeAccount
    {
        public string UserName { get; set; }

        public void ChannelNewVideoHandle(string videoName)
        {
            Console.WriteLine($"Yotube Account : {UserName}-> Channel Published A new Video {videoName}");
        }

    }
}
