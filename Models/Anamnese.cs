namespace OdontoAnamnese_API.Models
{
    public class Anamnese
    {
        public int Id { get; set; }

        // Identificação do Paciente
        public int PacienteId { get; set; }
        public string NomeCompleto { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string Genero { get; set; } = string.Empty; // Masculino, Feminino, Outro

        // Contato
        public string Endereco { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ContatoEmergencia { get; set; } = string.Empty;

        // Histórico Médico
        public string DoencasCronicas { get; set; } = string.Empty; // Diabetes, Hipertensão, etc.
        public string Alergias { get; set; } = string.Empty; // Medicamentos, alimentos, materiais
        public string Medicamentos { get; set; } = string.Empty; // Medicamentos em uso contínuo
        public string CirugiasAnteriores { get; set; } = string.Empty; // Histórico de cirurgias

        // Hábitos e Estilo de Vida
        public bool Fumante { get; set; }
        public bool ConsomeAlcool { get; set; }
        public string NivelAtividadeFisica { get; set; } = string.Empty; // Sedentário, Moderado, Ativo

        // Informações Odontológicas
        public string HistoricoOdontologico { get; set; } = string.Empty;
        public bool TemMedoOdontologico { get; set; }
        public string DescricaoMedoOdontologico { get; set; } = string.Empty;

        // Dados da Anamnese
        public DateTime DataPreenchimento { get; set; }
        public DateTime? DataAprovacao { get; set; }
        public int? DentistaAprovadorId { get; set; }

        // Status e Observações
        public string Status { get; set; } = "Pendente"; // Pendente, Aprovada, Rejeitada
        public string Observacoes { get; set; } = string.Empty;

        // Rastreabilidade
        public int AlunoResponsavelId { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataUltimaAtualizacao { get; set; }
    }
}
