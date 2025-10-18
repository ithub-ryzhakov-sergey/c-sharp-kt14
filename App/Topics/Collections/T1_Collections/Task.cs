using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace App.Topics.Collections.T1_Collections
{
    public static class CollectionsTasks
    {
        public static ArrayList FilterUniqueStringsNonGeneric(IEnumerable source)
        {
            var result = new ArrayList();
            var seen = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

            foreach (var item in source)
            {
                if (item is string str)
                {
                    var trimmed = str.Trim();
                    if (!string.IsNullOrEmpty(trimmed) && !seen.Contains(trimmed))
                    {
                        seen.Add(trimmed);
                        result.Add(trimmed);
                    }
                }
            }

            return result;
        }

        public static List<string> FilterUniqueStringsGeneric(IEnumerable<string> source)
        {
            var result = new List<string>();
            var seen = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

            foreach (var str in source)
            {
                if (str != null)
                {
                    var trimmed = str.Trim();
                    if (!string.IsNullOrEmpty(trimmed) && !seen.Contains(trimmed))
                    {
                        seen.Add(trimmed);
                        result.Add(trimmed);
                    }
                }
            }

            return result;
        }
    }
}