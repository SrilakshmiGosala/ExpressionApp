namespace ExpressionApp.Models
{
    public class ExpressionResult
    {
        public int Id { get; set; }
        public string Expression { get; set; }
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public double Result { get; set; }
        public string UserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}