namespace ManTranslator.Domain
{
    public class TraduccionMan
    {
        public Guid Id { get; set; }
        public string FraseOriginal { get; set; } = string.Empty;
        public string SignificadoReal { get; set; } = string.Empty;
    }
}
