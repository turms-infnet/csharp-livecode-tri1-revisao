using System;
using System.Collections.Generic;
using System.Text;

namespace CsharpLivecodeTri1Revisao;

// A classe Program é o ponto de partida do aplicativo.
// Ela é "public class" (não "static class"), mas TODOS os métodos dela são "static".
// Por quê? Porque nunca vamos escrever "new Program()". Quem chama o Main é o próprio .NET,
// e ele precisa chamar SEM criar objeto. Por isso o Main é static, e todo método
// que o Main chama diretamente também precisa ser static.
public class Program
{
    // MAIN: o primeiro método executado.
    //   static void Main(string[] args)
    //   void -> não devolve nada.
    public static void Main(string[] args)
    {
        // Faz o terminal mostrar acentos (ã, é, ç) corretamente.
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // VARIÁVEL LOCAL: existe só dentro do Main.
        // Criamos o gerenciador UMA vez (ele já carrega o JSON no construtor).
        // Os outros métodos não enxergam variável de dentro do Main, então
        // vamos ENTREGAR o gerenciador a eles por PARÂMETRO (veja MenuCadastrar(gerenciador)).
        GerenciadorClientes gerenciador = new GerenciadorClientes();

        // Variável de controle do menu: enquanto for true, o menu continua aparecendo.
        bool executando = true;

        while (executando)
        {
            Console.Clear(); // limpa a tela
            Console.WriteLine("==================================================");
            Console.WriteLine("    SISTEMA DE GESTÃO DE USUÁRIOS & CLIENTES      ");
            Console.WriteLine("==================================================");
            Console.WriteLine("1 - Adicionar Usuário");
            Console.WriteLine("2 - Listar Todos os Usuários");
            Console.WriteLine("3 - Buscar Usuário por CPF");
            Console.WriteLine("4 - Encerrar Programa");
            Console.WriteLine("==================================================");
            Console.Write("Digite a opção desejada: ");

            string opcao = LerTexto();

            // switch = vários "if/elif" comparando a MESMA variável.
            // Cada "case" termina com "break" (diferente do Python, que nem tem switch).
            switch (opcao)
            {
                case "1":
                    MenuCadastrar(gerenciador);
                    break;
                case "2":
                    MenuListarTodos(gerenciador);
                    break;
                case "3":
                    MenuBuscarPorCpf(gerenciador);
                    break;
                case "4":
                    executando = false; // o while vai parar na próxima volta
                    Console.WriteLine("\nPrograma encerrado com sucesso. Até logo!");
                    break;
                default: // qualquer outra coisa (como o "else")
                    Console.WriteLine("\n[Opção Inválida!] Pressione ENTER para tentar novamente.");
                    Console.ReadLine();
                    break;
            }
        }
    }

    // ---------------------------------------------------------------
    // LerTexto: nosso "input()" do Python, já com Trim.
    //   private -> só o Program usa
    //   static  -> chamado por outros métodos static
    //   string  -> DEVOLVE um texto
    //   ()      -> não recebe parâmetros
    // ---------------------------------------------------------------
    private static string LerTexto()
    {
        string texto = Console.ReadLine();

        // Console.ReadLine() devolve null se a entrada for encerrada (Ctrl+Z / Ctrl+D).
        // Guard clause: nesse caso devolvemos texto vazio, para o resto do código não quebrar.
        if (texto == null)
        {
            return "";
        }

        // Trim remove espaços do começo e do fim (igual ao .strip() do Python).
        return texto.Trim();
    }

    // ---------------------------------------------------------------
    // OPÇÃO 1: CADASTRAR
    //   void -> só EXECUTA uma ação (mostra, pergunta, salva). Não devolve nada.
    // ---------------------------------------------------------------
    private static void MenuCadastrar(GerenciadorClientes gerenciador)
    {
        Console.Clear();
        Console.WriteLine("--- CADASTRO DE NOVO USUÁRIO ---");

        Console.Write("Digite o Nome: ");
        string nome = LerTexto();

        Console.Write("Digite o Telefone: ");
        string telefone = LerTexto();

        Console.Write("Digite o CPF (com ou sem pontuação): ");
        string cpf = LerTexto();

        Console.Write("Digite o E-mail: ");
        string email = LerTexto();

        // GUARD CLAUSE 1: nome obrigatório
        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("\n[ERRO] O nome é obrigatório! Pressione ENTER para retornar.");
            Console.ReadLine();
            return; // sai do método: nada abaixo é executado
        }

        // GUARD CLAUSE 2: CPF com 11 números.
        // Primeiro limpamos (Sanitizar), depois validamos (EhValido).
        string cpfLimpo = CpfHelper.Sanitizar(cpf);
        if (!CpfHelper.EhValido(cpfLimpo))
        {
            Console.WriteLine("\n[ERRO] CPF inválido! Informe exatamente 11 números. Pressione ENTER para retornar.");
            Console.ReadLine();
            return;
        }

        // "new" cria o objeto (chama o construtor com 4 parâmetros).
        ClienteRecord novoCliente = new ClienteRecord(nome, telefone, cpf, email);

        // Adicionar devolve bool: true = cadastrou, false = CPF repetido.
        if (gerenciador.Adicionar(novoCliente))
        {
            Console.WriteLine($"\n[SUCESSO] Usuário '{nome}' cadastrado e salvo no arquivo JSON!");
        }
        else
        {
            Console.WriteLine($"\n[ERRO] O CPF '{novoCliente.ObterCpfFormatado()}' já está cadastrado no sistema!");
        }

        Console.WriteLine("\nPressione ENTER para voltar ao menu principal.");
        Console.ReadLine();
    }

    // ---------------------------------------------------------------
    // OPÇÃO 2: LISTAR TODOS
    // ---------------------------------------------------------------
    private static void MenuListarTodos(GerenciadorClientes gerenciador)
    {
        Console.Clear();
        Console.WriteLine("--- LISTAGEM DE USUÁRIOS CADASTRADOS ---");

        // GUARD CLAUSE: lista vazia
        if (gerenciador.TotalCadastrados == 0)
        {
            Console.WriteLine("\nNenhum usuário cadastrado até o momento.");
            Console.WriteLine("\nPressione ENTER para voltar ao menu principal.");
            Console.ReadLine();
            return;
        }

        ExibirTabelaFormatada(gerenciador.ObterTodos());

        Console.WriteLine("\n--------------------------------------------------");
        Console.WriteLine("1 - Voltar ao Menu Principal");
        Console.WriteLine("2 - Enviar Mensagem para a Lista Toda");
        Console.WriteLine("3 - Ver Histórico de Operações (lido do arquivo historico.txt)");
        Console.WriteLine("--------------------------------------------------");
        Console.Write("Escolha uma opção: ");

        string subOpcao = LerTexto();

        if (subOpcao == "2")
        {
            Console.Write("\nDigite a mensagem e pressione ENTER para enviar: ");
            string mensagem = LerTexto();

            Console.WriteLine("\n--- INICIANDO DISPARO DE MENSAGENS EM MASSA ---");

            // Entregamos a lista de clientes para um método que só conhece a INTERFACE.
            // (Explicação logo abaixo, em EnviarParaTodos.)
            EnviarParaTodos(gerenciador.ObterTodos(), mensagem);

            Console.WriteLine("\n[CONCLUÍDO] Envio finalizado. Veja acima o resultado de cada e-mail.");
            Console.WriteLine("Pressione ENTER para voltar ao menu principal.");
            Console.ReadLine();
        }
        else if (subOpcao == "3")
        {
            MostrarHistorico(gerenciador);
        }
    }

    // ---------------------------------------------------------------
    // EnviarParaTodos  ->  POLIMORFISMO DINÂMICO + "tipar pela abstração"
    //
    // Repare no tipo do parâmetro: IEnumerable<INotificavel>.
    // Este método NÃO sabe o que é um ClienteRecord. Ele só sabe que cada item
    // "assinou o contrato INotificavel", ou seja, tem EnviarNotificacao.
    //
    // Vantagem: amanhã criamos um FornecedorRecord (que também assina o contrato)
    // e este método continua funcionando SEM nenhuma alteração.
    //
    // Em tempo de execução, o .NET descobre o tipo REAL de cada objeto e chama
    // a versão certa de EnviarNotificacao. Isso é o polimorfismo dinâmico.
    // ---------------------------------------------------------------
    private static void EnviarParaTodos(IEnumerable<INotificavel> destinatarios, string mensagem)
    {
        // IMPORTANTE: dentro de um foreach NÃO devemos modificar a coleção que está sendo percorrida
        // (adicionar ou remover itens costuma lançar InvalidOperationException).
        // Aqui só LEMOS os destinatários, então é seguro.
        foreach (INotificavel destinatario in destinatarios)
        {
            destinatario.EnviarNotificacao(mensagem);
        }
    }

    // ---------------------------------------------------------------
    // MostrarHistorico: lê o arquivo de texto (streaming) e imprime cada linha.
    // ---------------------------------------------------------------
    private static void MostrarHistorico(GerenciadorClientes gerenciador)
    {
        Console.Clear();
        Console.WriteLine("--- HISTÓRICO DE OPERAÇÕES ---");
        Console.WriteLine();

        List<string> linhas = gerenciador.LerHistorico();

        if (linhas.Count == 0)
        {
            Console.WriteLine("Nenhuma operação registrada ainda.");
        }
        else
        {
            foreach (string linha in linhas)
            {
                Console.WriteLine(linha);
            }
        }

        Console.WriteLine("\nPressione ENTER para voltar ao menu principal.");
        Console.ReadLine();
    }

    // ---------------------------------------------------------------
    // OPÇÃO 3: BUSCAR POR CPF (com submenu)
    // ---------------------------------------------------------------
    private static void MenuBuscarPorCpf(GerenciadorClientes gerenciador)
    {
        Console.Clear();
        Console.WriteLine("--- BUSCA DE USUÁRIO POR CPF ---");
        Console.Write("Digite o CPF do usuário (com ou sem pontuação): ");
        string cpfBusca = LerTexto();

        // PADRÃO TryXxx com OUT:
        //   "out ClienteRecord cliente" declara a variável "cliente" AQUI MESMO
        //   e o método TentarBuscarPorCpf preenche ela para nós.
        //   O "!" inverte: "se NÃO achou...".
        if (!gerenciador.TentarBuscarPorCpf(cpfBusca, out ClienteRecord cliente))
        {
            Console.WriteLine("\n[NÃO ENCONTRADO] Nenhum usuário localizado com o CPF informado.");
            Console.WriteLine("Pressione ENTER para retornar ao menu.");
            Console.ReadLine();
            return;
        }

        // Daqui para baixo, "cliente" com certeza é um cliente real.
        bool noSubMenu = true;

        while (noSubMenu)
        {
            Console.Clear();
            Console.WriteLine("--- USUÁRIO ENCONTRADO ---");

            // A tabela espera uma coleção, então criamos uma List com um único cliente.
            List<ClienteRecord> listaComUm = new List<ClienteRecord>();
            listaComUm.Add(cliente);
            ExibirTabelaFormatada(listaComUm);

            Console.WriteLine("\n--------------------------------------------------");
            Console.WriteLine("1 - Voltar ao Menu Principal");
            Console.WriteLine("2 - Deletar os Dados Deste Usuário");
            Console.WriteLine("3 - Enviar Mensagem Individual");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("Escolha uma opção: ");

            string subOpcao = LerTexto();

            switch (subOpcao)
            {
                case "1":
                    noSubMenu = false;
                    break;

                case "2":
                    Console.Write($"\nTem certeza que deseja deletar o usuário '{cliente.Nome}'? (S/N): ");
                    string confirmacao = LerTexto().ToUpper(); // ToUpper: "s" vira "S"

                    if (confirmacao == "S")
                    {
                        gerenciador.Deletar(cliente.CpfRaw);
                        Console.WriteLine("\n[SUCESSO] Usuário removido do sistema e do arquivo JSON!");
                        Console.WriteLine("Pressione ENTER para voltar ao menu principal.");
                        Console.ReadLine();
                        noSubMenu = false;
                    }
                    else
                    {
                        Console.WriteLine("\nOperação cancelada. Pressione ENTER para continuar.");
                        Console.ReadLine();
                    }
                    break;

                case "3":
                    Console.Write("\nDigite a mensagem e pressione ENTER para enviar: ");
                    string mensagem = LerTexto();

                    // Aqui temos UM cliente concreto em mãos, então chamamos direto.
                    cliente.EnviarNotificacao(mensagem);

                    Console.WriteLine("\n[CONCLUÍDO] Envio finalizado. Veja acima o resultado do e-mail.");
                    Console.WriteLine("Pressione ENTER para voltar ao menu principal.");
                    Console.ReadLine();
                    noSubMenu = false;
                    break;

                default:
                    Console.WriteLine("\nOpção inválida! Pressione ENTER para tentar novamente.");
                    Console.ReadLine();
                    break;
            }
        }
    }

    // ---------------------------------------------------------------
    // ExibirTabelaFormatada
    //   void -> só imprime
    //
    // O parâmetro é IEnumerable<PessoaRecord> (a SUPERCLASSE), e não ClienteRecord.
    // Por quê? Porque a tabela só mostra Nome, Telefone, CPF e E-mail, e TUDO isso
    // já existe em PessoaRecord. Se um dia tivermos FornecedorRecord, a mesma tabela serve.
    // Regra de ouro: peça sempre o tipo MAIS GENÉRICO que ainda tenha o que você precisa.
    //
    // (Passamos uma coleção de ClienteRecord e o C# aceita, porque todo ClienteRecord É UMA PessoaRecord.)
    // ---------------------------------------------------------------
    private static void ExibirTabelaFormatada(IEnumerable<PessoaRecord> pessoas)
    {
        Console.WriteLine();

        // {"Nome",-18} = escreva "Nome" ocupando 18 espaços, ALINHADO À ESQUERDA (o "-" faz isso).
        // Sem o "-" ficaria alinhado à direita.
        Console.WriteLine($"{"Nome",-18} | {"Telefone",-14} | {"CPF",-16} | {"E-mail",-25}");
        Console.WriteLine(new string('-', 80)); // uma linha de 80 traços

        foreach (PessoaRecord p in pessoas)
        {
            // Operador ternário:  condição ? valorSeVerdadeiro : valorSeFalso
            // Se o nome tem mais de 16 letras, corta em 13 e coloca "..." (total 16).
            string nomeExibicao = p.Nome.Length > 16 ? p.Nome.Substring(0, 13) + "..." : p.Nome;

            Console.WriteLine($"{nomeExibicao,-18} | {p.Telefone,-14} | {p.ObterCpfMascarado(),-16} | {p.Email,-25}");
        }
    }
}
