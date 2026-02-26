namespace Halda.Core.DTO.MobileDTO
{
    public class MemberDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string Image64 { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsFollowing { get; set; }
    }

    public class PageInfo
    {
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int PageCount { get; set; }
        public int TotalRecordCount { get; set; }
    }

    public class PagedResponse<T>
    {
        public PageInfo PageInfo { get; set; }
        public List<T> MemberList { get; set; }
    }

}
