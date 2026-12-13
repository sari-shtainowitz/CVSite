using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class RepositoryInfo
    {
        public string Name { get; set; } = "";
        public IEnumerable<string> Languages { get; set; } = [];
        public DateTimeOffset? LastCommit { get; set; }
        public int Stars { get; set; }
        public int PullRequests { get; set; }
        public string Url { get; set; } = "";
        public string? Homepage { get; set; }
    }
}

