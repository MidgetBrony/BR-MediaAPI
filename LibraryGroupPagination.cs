
using System;

namespace BR_MediaAPI
{
    internal static class LibraryGroupPagination
    {
        internal const int SingleRowLimit = 10;
        internal const int PagedSize = 8;

        internal static int PageSize(int count) => count <= SingleRowLimit ? SingleRowLimit : PagedSize;
        internal static int PageCount(int count) => count <= 0 ? 0 : 1 + (count - 1) / PageSize(count);
        internal static int PageOf(int index, int count) => count <= 0 ? 0 :
            Math.Max(0, Math.Min(index, count - 1)) / PageSize(count);
    }
}