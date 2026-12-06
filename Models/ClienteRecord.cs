// "using" no topo = "vou usar coisas que moram neste namespace".
// DateTime e Console moram em System.
using System;

namespace CsharpLivecodeTri1Revisao;

// public record ClienteRecord : PessoaRecord, INotificavel
//
//   :  (dois pontos)  -> herança e interfaces.
//   PessoaRecord      -> HERDA tudo de PessoaRecord (Nome, Telefone, Email, CpfRaw...).
//                        Só pode haver UMA classe-pai.
//   INotificavel      -> ASSINA o contrato. Pode assinar várias interfaces, separadas por vírgula.
//                        Por isso este record é OBRIGADO a ter o método EnviarNotificacao.
public record ClienteRecord : PessoaRecord, INotificavel
{
    // Propriedade própria do cliente (a Pessoa não tem isso).
    // DateTime.Now = data e hora do computador no momento em que o objeto é criado.
    public DateTime DataCadastro { get; init; } = DateTime.Now;

    // CONSTRUTOR VAZIO
    // ": base()" = "chame primeiro o construtor vazio do PAI (PessoaRecord)".
    // Usado pelo leitor de JSON quando carrega o arquivo.
    public ClienteRecord() : base() { }

    // CONSTRUTOR COM DADOS
    // ": base(nome, telefone, cpf, email)" = repassa os parâmetros para o construtor do PAI.
    // O pai guarda os valores; o filho não precisa repetir esse trabalho.
    public ClienteRecord(string nome, string telefone, string cpf, string email)
        : base(nome, telefone, cpf, email)
    {
        // Corpo vazio: não há nada extra para fazer.
    }

    // IMPLEMENTAÇÃO DO CONTRATO (INotificavel)
    // A assinatura precisa ser IDÊNTICA à da interface: void EnviarNotificacao(string mensagem)
    // Aqui é onde decidimos o COMO: mostramos o que será enviado e chamamos a
    // ferramenta ServicoEmail, que envia o e-mail pelo Gmail.
    public void EnviarNotificacao(string mensagem)
    {
        Console.WriteLine();
        Console.WriteLine($"[ENVIANDO E-MAIL] -> Para: {Nome} ({Email})");
        Console.WriteLine($"   Mensagem: \"{mensagem}\"");   // \" imprime aspas dentro do texto

        // Chamada a um método static: pelo NOME DA CLASSE, sem "new".
        ServicoEmail.Enviar(Nome, Email, mensagem);
    }
}
