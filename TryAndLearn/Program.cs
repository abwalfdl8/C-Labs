using System.IO;

namespace TryAndLearn
{
   
    internal class Program
    {
        static void Main(string[] args)
        {
            YoutupeChannel channel = new YoutupeChannel();//publisher

            YoutupeAccount account1 = new YoutupeAccount() {UserName="Ahmed"};  //listener subscriper
            YoutupeAccount account2 = new YoutupeAccount() {UserName="Mohamed"};  
            YoutupeAccount account3 = new YoutupeAccount() {UserName="Abd Al-Aziz"};
            Youtube youtube = new Youtube();

            channel.newVideoDel += account1.ChannelNewVideoHandle;
            channel.newVideoDel += account2.ChannelNewVideoHandle;
            //channel.newVideoDel += account3.ChannelNewVideoHandle;
            channel.newVideoDel += youtube.ShowTopNewVideo;

            channel.OnAddNewVideo("video1");
            Console.WriteLine("----------------------------");
            channel.OnAddNewVideo("video2");
            Console.WriteLine("----------------------------");
            channel.OnAddNewVideo("video3");

            //






        }
    }
}
