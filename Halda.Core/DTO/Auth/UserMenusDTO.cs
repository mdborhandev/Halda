namespace Halda.Core.DTO.Auth.UserMenusDTO
{
    public class UserMenusDTO
    {
        public string CompanyId { get; set; } = string.Empty;
        public string MenuItemId { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string Tag { get; set; } = string.Empty;
        public string FeatureID { get; set; } = string.Empty;
        public string FeatureName { get; set; } = string.Empty;
        public string ProductId {  get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int ViewId { get; set; } = 0;

        public string UserId { get; set; } = string.Empty;

        public bool FullAccess { get; set; }
        public bool Create { get; set; }
        public bool Edit { get; set; }
        public bool Delete { get; set; }
        public bool View { get; set; }
        public bool Report { get; set; }
        public bool IsDisplay { get; set; }

    }

}