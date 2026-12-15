namespace DemoProject.Data.Models
{
    public class PersonType
    {
        public int Id { get; set; }
        public Int64 PersonId { get; set; }
        public Person Person { get; set; }
        public string Name { get; set; } = "Person";
    }
}
