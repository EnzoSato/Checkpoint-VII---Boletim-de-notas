namespace BoletimNotas.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Grade1 { get; set; }
        public double Grade2 { get; set; }

        // Propriedade calculada automaticamente para a Média
        public double Average => (Grade1 + Grade2) / 2;

        // Lógica de Status com base na média da UNINOVE (Média 6)
        public string Status 
        {
            get
            {
                if (Average >= 6.0) return "Aprovado";
                if (Average >= 4.0) return "Recuperação";
                return "Reprovado";
            }
        }
    }
}