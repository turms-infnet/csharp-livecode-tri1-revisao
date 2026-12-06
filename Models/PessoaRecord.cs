namespace CsharpLivecodeTri1Revisao;

// "abstract record" = um MOLDE que não pode ser usado sozinho.
//   record   -> tipo de dados imutável: depois de criado, os valores não mudam.
//               Dois records com os mesmos valores são considerados IGUAIS (value equality).
//   abstract -> você NÃO pode escrever "new PessoaRecord(...)".
//               Ele existe só para ser herdado (ex.: ClienteRecord).
//
// Pense assim: "Pessoa" é uma ideia genérica. No sistema só existem Clientes de verdade.
public abstract record PessoaRecord
{
    // PROPRIEDADES AUTO-IMPLEMENTADAS
    //   public           -> pode ser lida de fora
    //   string           -> tipo do dado (texto)
    //   Nome             -> nome da propriedade (sempre com letra MAIÚSCULA no começo)
    //   { get; init; }   -> get = pode LER a qualquer momento
    //                       init = só pode ESCREVER na hora de criar o objeto (depois fica travado)
    //   = string.Empty   -> valor inicial: texto vazio "" (evita ficar null)
    public string Nome { get; init; } = string.Empty;
    public string Telefone { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;

    // Guardamos o CPF SÓ com números ("Raw" = cru, sem pontuação).
    // Esse valor também será a CHAVE do dicionário no GerenciadorClientes.
    public string CpfRaw { get; init; } = string.Empty;

    // CONSTRUTOR 1: vazio (sem parâmetros).
    // O leitor de JSON precisa dele para criar o objeto e depois preencher as propriedades.
    //   protected -> só esta classe e quem herda dela (ClienteRecord) podem chamar.
    protected PessoaRecord() { }

    // CONSTRUTOR 2: recebe os dados e já preenche tudo.
    // Construtor = método especial que roda quando você escreve "new". Tem o MESMO nome da classe
    // e não tem tipo de retorno (nem void).
    protected PessoaRecord(string nome, string telefone, string cpf, string email)
    {
        Nome = nome;          // propriedade (maiúscula) recebe o parâmetro (minúscula)
        Telefone = telefone;
        Email = email;

        // Chamamos o método static da classe CpfHelper para limpar o CPF antes de guardar.
        CpfRaw = CpfHelper.Sanitizar(cpf);
    }

    // MÉTODOS (e não propriedades!) para mostrar o CPF bonito.
    // Por que métodos? Porque propriedades públicas são gravadas no arquivo JSON,
    // e não queremos guardar o CPF repetido de 3 jeitos diferentes.
    //
    // "=>" é uma forma curta de escrever "{ return ...; }" quando o método tem uma linha só.
    public string ObterCpfFormatado() => CpfHelper.FormatarCompleto(CpfRaw);
    public string ObterCpfMascarado() => CpfHelper.FormatarMascarado(CpfRaw);
}
