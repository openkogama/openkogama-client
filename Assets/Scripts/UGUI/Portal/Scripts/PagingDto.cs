using System;

namespace UGUI.Portal.Scripts
{
    [Serializable]
    public class PagingDto
    {
        public int count;
        public int total;
        public int page;
        public int pages;
        public PagingLinkDto[] paging_links;

        public PagingDto() { }
    }
}
