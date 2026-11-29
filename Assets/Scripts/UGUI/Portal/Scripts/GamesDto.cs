using System;
using UnityEngine.Scripting;

namespace UGUI.Portal.Scripts
{
    [Serializable]
    public class GamesDto
    {
        public GameDto[] data;
        public PagingDto paging;

        [Preserve]
        public GamesDto() { }
    }
}
