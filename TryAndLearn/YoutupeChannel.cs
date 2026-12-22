using System;
using System.Collections.Generic;
using System.Text;

namespace TryAndLearn
{
    //publisher
    internal class YoutupeChannel
    {
        public string Name { get; set; }
        //1-Delgete
        public event Action<string> newVideoDel;

        public void OnAddNewVideo(string videoName)
        {
           //2-Invocation
           if(newVideoDel != null) 
             newVideoDel?.Invoke(videoName);   
        }


    }

}
