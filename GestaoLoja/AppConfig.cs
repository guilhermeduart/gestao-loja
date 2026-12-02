namespace GestaoLoja
{
    public class AppConfig
    {
        // Representa a string de conexão padrão
        public string DefaultConnection { get; set; }

        // Representa configurações adicionais que possam existir
        public EmailConfig EmailConf { get; set; }
        public LoggingConfig Logging { get; set; }

        // Exemplo de uma subclasse para configurar o email (se aplicável)
        public class EmailConfig
        {
            public string SmtpServer { get; set; }
            public int Port { get; set; }
            public string SenderEmail { get; set; }
            public string SenderName { get; set; }
        }

        // Exemplo de configuração de logging
        public class LoggingConfig
        {
            public string LogLevel { get; set; }
        }
    }
}
