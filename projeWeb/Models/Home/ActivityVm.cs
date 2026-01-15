namespace projeWeb.Models.Home
{
    public class ActivityVm
    {
        public string Operation { get; set; } = "";
        public string TableName { get; set; } = "";
        public string PerformedBy { get; set; } = "";
        public DateTime Date { get; set; }
    }
}
