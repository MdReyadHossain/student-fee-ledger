namespace backend_asp_template.Helpers.Utils
{
    public class WithPagination<T>
    {
        public List<T> Rows { get; set; } = default!;
        public int Count { get; set; }
        public int Page { get; set; }
        public int PerPage { get; set; }
        public int Pages { get; set; }
    }
}
