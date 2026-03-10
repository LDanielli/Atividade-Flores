namespace Lulu.Models
{
    public class Flor
    {
        public int Florid { get; set; }
        public string? Nome { get; set; }
        public string? Tipo { get; set; } 

        public string? Especie {  get; set; }
        public string? Cor { get; set; }
        public string? Aroma { get; set; }
        public string? Tamanho { get; set; }
        public double Valor { get; set; }

        public bool Validate() 
        {
            if (string.IsNullOrEmpty(Tipo)
                || string.IsNullOrEmpty(Especie)
                || string.IsNullOrEmpty(Cor)
                || string.IsNullOrEmpty(Aroma)
            ) return false;

            return true;
        }

    }
}
