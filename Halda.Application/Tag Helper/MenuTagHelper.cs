namespace Halda.Application.Helpers
{
    public static class MenuTagHelper
    {
        public static List<string> GetActionsFromTag(string tag)
        {
            return tag switch
            {
                "View" => new List<string> { "View" },
                "Create" => new List<string> { "Create" },
                "Edit" => new List<string> { "Edit" },
                "Delete" => new List<string> { "Delete" },
                "Report" => new List<string> { "Report" },
                "Create Or Edit" => new List<string> { "Create", "Edit" },
                "Create Edit or Delete" => new List<string> { "Create", "Edit", "Delete" },
                _ => new List<string>()
            };
        }
    }
}
