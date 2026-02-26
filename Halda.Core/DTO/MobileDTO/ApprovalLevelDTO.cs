 
 public class ApprovalLevelDTO
    {
                public string? Id { get; set; }

        public int LevelOrder { get; set; }  
        public string? Description { get; set; }  

        public string? ApproverId { get; set; } 

        public string? ApprovalType { get; set; }  

        public string? AssociatedId { get; set; }  
        public string? AssociatedType { get; set; }  
        public string? AssociatedName { get; set; }
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
    }