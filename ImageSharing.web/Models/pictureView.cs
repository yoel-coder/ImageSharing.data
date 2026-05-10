using Imagesharing.data;

namespace ImageSharing.web.Models
{
    public class pictureView
    {

        public string imagepath { get; set; }
        public int views { get; set; }
        public bool hasAcsess {  get; set; }
        public int imageId { get; set; }
       public String message { get; set; }
    }
}
