namespace MauiEventoApp.Models
{
    public class Evento
    {
        public Local LocalSelecionado { get; set; }
        public string NomeEvento { get; set; }
        public int QntPart { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public double ValorPart { get; set; }
        public int Estadia
        {
            get => DataTermino.Subtract(DataInicio).Days;
        }
        public double ValorTotal
        {
            get
            {
                double total = QntPart * ValorPart;
                return total;
            }
        }
    }
}
