using System;

namespace UGUI.Portal.Scripts
{
    [Serializable]
    public class PagingLinkDto
    {
        public string url;
        public string title;
        public bool is_link;
        public bool is_current;

        public PagingLinkDto() { }
    }
}
