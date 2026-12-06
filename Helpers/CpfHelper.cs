namespace CsharpLivecodeTri1Revisao;

// "static class" = uma classe-FERRAMENTA.
// Ela só tem funções utilitárias e NUNCA vira objeto: você não escreve "new CpfHelper()".
// Você chama direto pelo nome da classe:  CpfHelper.Sanitizar("123.456.789-01")
//
// Em Python seria parecido com um arquivo de funções soltas (cpf_utils.py).
// Regra: dentro de uma static class, TODOS os membros também precisam ser static.
public static class CpfHelper
{
    // ---------------------------------------------------------------
    // MÉTODO 1: Sanitizar
    //   public  -> qualquer arquivo do projeto pode chamar
    //   static  -> pertence à CLASSE (chamamos com CpfHelper.Sanitizar), não a um objeto
    //   string  -> TIPO DE RETORNO: este método devolve um texto
    //   Sanitizar -> nome do método
    //   (string cpf) -> PARÂMETRO normal: recebe uma cópia do texto que você passar
    // ---------------------------------------------------------------
    public static string Sanitizar(string cpf)
    {
        // GUARD CLAUSE (cláusula de guarda): trata o caso "ruim" logo no começo
        // e sai com return. Assim o resto do método não precisa de if aninhado.
        if (string.IsNullOrWhiteSpace(cpf))
        {
            return string.Empty; // texto vazio ""
        }

        // Replace troca um pedaço do texto por outro.
        // Aqui trocamos "." "-" e " " por "" (nada), ou seja, REMOVEMOS.
        // Strings são imutáveis: Replace não altera o original, devolve um texto NOVO.
        string limpo = cpf.Replace(".", "").Replace("-", "").Replace(" ", "");

        return limpo; // devolve o resultado para quem chamou
    }

    // ---------------------------------------------------------------
    // MÉTODO 2: EhValido
    //   bool -> devolve true (válido) ou false (inválido)
    // Atenção: confere só o FORMATO (11 números). Não calcula os dígitos verificadores.
    // ---------------------------------------------------------------
    public static bool EhValido(string cpfLimpo)
    {
        // Guard clause 1: CPF precisa ter exatamente 11 caracteres
        if (cpfLimpo.Length != 11)
        {
            return false;
        }

        // Guard clause 2: todos os caracteres precisam ser dígitos.
        // foreach lê o texto letra por letra (char = um caractere).
        foreach (char letra in cpfLimpo)
        {
            if (!char.IsDigit(letra)) // "!" significa NÃO. Se NÃO for dígito...
            {
                return false;         // ...já sabemos que é inválido, então saímos.
            }
        }

        // Se passou pelas duas guardas, está tudo certo.
        return true;
    }

    // ---------------------------------------------------------------
    // MÉTODO 3: FormatarCompleto   ->  12345678901  vira  123.456.789-01
    // ---------------------------------------------------------------
    public static string FormatarCompleto(string cpfLimpo)
    {
        // Se não tem 11 dígitos não dá para formatar: devolve do jeito que veio.
        if (cpfLimpo.Length != 11)
        {
            return cpfLimpo;
        }

        // Substring(posiçãoInicial, quantidade) recorta um pedaço do texto.
        // As posições começam em 0 (igual ao Python).
        //   Substring(0, 3) -> 3 letras a partir da posição 0 -> "123"
        string parte1 = cpfLimpo.Substring(0, 3);
        string parte2 = cpfLimpo.Substring(3, 3);
        string parte3 = cpfLimpo.Substring(6, 3);
        string digitos = cpfLimpo.Substring(9, 2);

        // $"..." é a interpolação de string (igual ao f"..." do Python).
        return $"{parte1}.{parte2}.{parte3}-{digitos}";
    }

    // ---------------------------------------------------------------
    // MÉTODO 4: FormatarMascarado   ->  12345678901  vira  123.456.789-**
    // Esconde os 2 últimos dígitos para proteger o dado pessoal (LGPD).
    // ---------------------------------------------------------------
    public static string FormatarMascarado(string cpfLimpo)
    {
        if (cpfLimpo.Length != 11)
        {
            return cpfLimpo;
        }

        string parte1 = cpfLimpo.Substring(0, 3);
        string parte2 = cpfLimpo.Substring(3, 3);
        string parte3 = cpfLimpo.Substring(6, 3);

        return $"{parte1}.{parte2}.{parte3}-**";
    }
}
