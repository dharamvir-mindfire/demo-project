namespace DemoProject.Data.Models
{
    public class TodoType
    {
        public int Id { get; set; }
        public Int64 TodoId { get; set; }
        public Todo Todo { get; set; }
        public string Name { get; set; } = "Todo";
    }
}
