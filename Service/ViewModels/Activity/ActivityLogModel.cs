namespace Service.ViewModels.Activity
{
    public class ActivityLogModel
    {
        public string? Type { get; set; }

        public string? ResourceName { get; set; }

        public string? Activity { get; set; }

        public string? ParamList { get; set; }

        public int UserId { get; set; }
    }
}
