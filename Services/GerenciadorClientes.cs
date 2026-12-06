using System;
using System.Collections.Generic;   // Dictionary e List moram aqui
using System.IO;                    // File, Path, StreamWriter e StreamReader moram aqui
using System.Text.Json;             // JsonSerializer mora aqui

namespace CsharpLivecodeTri1Revisao;

// Esta classe NÃO é static: ela guarda ESTADO (a tabela de clientes).
// Por isso, para usar, precisamos CRIAR UM OBJETO com "new GerenciadorClientes()".
// Compare: CpfHelper (static)        = caixa de ferramentas, sem dados.
//          GerenciadorClientes       = objeto que "lembra" dos clientes.
public class GerenciadorClientes
{
    // =====================================================================
    //  CAMPOS (as "variáveis que moram dentro da classe")
    // =====================================================================

    // ---- O QUE É "readonly"? ------------------------------------------------
    // Pense numa VARIÁVEL como uma ETIQUETA colada em uma CAIXA:
    //
    //        [ etiqueta: _tabelaClientes ]  --->  [ CAIXA com os clientes ]
    //
    // "readonly" = COLA a etiqueta na caixa. Depois de colada:
    //   - você NÃO pode trocar a etiqueta para outra caixa:
    //         _tabelaClientes = new Dictionary<...>();   // ERRO de compilação (CS0191)
    //   - mas você PODE mexer DENTRO da caixa (Add, Remove, Clear...):
    //         _tabelaClientes.Add(cpf, cliente);          // OK!
    //
    // Quando dá valor? Só em DOIS lugares: na própria linha da declaração
    // ou dentro do construtor. Em qualquer outro método, não.
    //
    // Por que usar? Segurança: ninguém "joga fora" a tabela sem querer
    // e troca por uma vazia no meio do programa.
    //
    // Cuidado: readonly NÃO deixa o conteúdo imutável! Só a etiqueta é travada.
    // (Quem trava o CONTEÚDO é o "init" dos records, que vimos na PessoaRecord.)
    // -------------------------------------------------------------------------

    // Caminho do arquivo JSON (os dados dos clientes).
    //   private   -> só esta classe enxerga
    //   readonly  -> o caminho não muda depois de definido.
    // Repare: aqui NÃO damos valor. Quem dá é o CONSTRUTOR (abaixo), que é o
    // segundo lugar onde um campo readonly pode receber valor.
    private readonly string _caminhoArquivoJson;

    // Caminho do arquivo de texto com o histórico (usado no exemplo de STREAMING).
    private readonly string _caminhoHistorico;

    // DICIONÁRIO = parecido com o dict do Python.
    //   Dictionary<string, ClienteRecord>
    //                 ^ chave        ^ valor
    //   Chave = CPF só com números. Valor = o cliente inteiro.
    // Busca por chave é instantânea (O(1)), sem percorrer a lista toda.
    // readonly: a etiqueta é fixa, mas podemos adicionar e remover itens dentro dele.
    private readonly Dictionary<string, ClienteRecord> _tabelaClientes =
        new Dictionary<string, ClienteRecord>();

    // =====================================================================
    //  CONSTRUTOR
    // =====================================================================

    // Roda UMA vez, quando o objeto é criado com "new".
    // Aqui montamos os caminhos dos arquivos e carregamos os clientes salvos.
    public GerenciadorClientes()
    {
        // AppDomain.CurrentDomain.BaseDirectory = a pasta onde o programa está rodando.
        // Path.Combine junta os pedaços com a barra certa do sistema (\ ou /).
        // Guardamos os arquivos numa pasta "arquivos", para não ficarem soltos
        // no meio dos arquivos do programa (.dll, .exe...).
        string pasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "arquivos");

        // Cria a pasta se ela não existir (se já existir, não faz nada).
        // Sem isso, gravar um arquivo numa pasta inexistente dá erro.
        if (!Directory.Exists(pasta))
        {
            Directory.CreateDirectory(pasta);   // só cria se a pasta ainda não existir
        }

        _caminhoArquivoJson = Path.Combine(pasta, "usuarios.json");
        _caminhoHistorico = Path.Combine(pasta, "historico.txt");

        CarregarDeJson();
    }

    // PROPRIEDADE SOMENTE LEITURA (calculada).
    // "=>" significa: toda vez que alguém ler TotalCadastrados, calcule _tabelaClientes.Count.
    public int TotalCadastrados => _tabelaClientes.Count;

    // =====================================================================
    //  OPERAÇÕES (adicionar, buscar, deletar, listar)
    // =====================================================================

    // ADICIONAR (devolve bool: true = deu certo, false = CPF repetido)
    public bool Adicionar(ClienteRecord cliente)
    {
        // ContainsKey pergunta: "essa chave já existe?"
        if (_tabelaClientes.ContainsKey(cliente.CpfRaw))
        {
            return false; // CPF duplicado: não adiciona
        }

        _tabelaClientes.Add(cliente.CpfRaw, cliente); // Add(chave, valor)
        SalvarEmJson();                               // grava o JSON (escrita NORMAL)
        RegistrarHistorico($"Cadastrou {cliente.Nome} (CPF {cliente.ObterCpfMascarado()})");
        return true;
    }

    // TENTAR BUSCAR -> o padrão "TryXxx" com parâmetro OUT
    //   bool                       -> devolve se ACHOU (true) ou NÃO (false)
    //   out ClienteRecord cliente  -> um SEGUNDO resultado, devolvido pelo parâmetro.
    //                                 "out" = este método é OBRIGADO a atribuir valor a "cliente"
    //                                 antes de terminar, mesmo quando não acha.
    public bool TentarBuscarPorCpf(string cpfDigitado, out ClienteRecord cliente)
    {
        string cpfLimpo = CpfHelper.Sanitizar(cpfDigitado);

        // TryGetValue = busca SEGURA. Se a chave não existir, devolve false e NÃO dá erro.
        // (Escrever _tabelaClientes[chave] com chave inexistente lança KeyNotFoundException!)
        // Ele também usa "out": se achar, coloca o cliente na variável "cliente".
        // Se não achar, coloca null nela. Nos dois casos a regra do out é cumprida.
        bool achou = _tabelaClientes.TryGetValue(cpfLimpo, out cliente);

        return achou;
    }

    // DELETAR (true = removeu, false = não existia)
    public bool Deletar(string cpfDigitado)
    {
        string cpfLimpo = CpfHelper.Sanitizar(cpfDigitado);

        // Remove devolve true se encontrou a chave e removeu.
        bool removeu = _tabelaClientes.Remove(cpfLimpo);

        if (removeu)
        {
            SalvarEmJson(); // só regrava o arquivo se algo realmente mudou
            RegistrarHistorico($"Removeu o CPF {CpfHelper.FormatarMascarado(cpfLimpo)}");
        }

        return removeu;
    }

    // OBTER TODOS
    // IEnumerable<ClienteRecord> = "qualquer coleção que eu consiga percorrer com foreach".
    // .Values = só os valores do dicionário (os clientes), sem as chaves.
    public IEnumerable<ClienteRecord> ObterTodos()
    {
        return _tabelaClientes.Values;
    }

    // =====================================================================
    //  ARQUIVO + JSON  (o coração da revisão)
    // =====================================================================
    //
    //  São DUAS conversões diferentes, em camadas. Não confunda!
    //
    //   OBJETOS C#  <==>  TEXTO JSON (uma string)  <==>  ARQUIVO NO DISCO
    //            Serialize /                  File.WriteAllText /
    //            Deserialize                  File.ReadAllText
    //
    //   1) Serialize / Deserialize  -> converte OBJETO <-> TEXTO (nada de arquivo aqui!)
    //   2) File.WriteAllText / ReadAllText -> grava / lê TEXTO <-> ARQUIVO (nada de JSON aqui!)
    //
    //  SALVAR  = Serialize (objeto vira texto)    e DEPOIS WriteAllText (texto vai pro arquivo)
    //  CARREGAR = ReadAllText (arquivo vira texto) e DEPOIS Deserialize (texto vira objeto)
    // =====================================================================

    // SALVAR: objeto C# -> texto JSON -> arquivo  (escrita "NORMAL": tudo de uma vez)
    private void SalvarEmJson()
    {
        // try/catch: se algo der errado (disco cheio, arquivo aberto em outro programa...),
        // o programa não "explode": cai no catch e mostra o aviso.
        try
        {
            // Opções de formatação do JSON.
            // WriteIndented = true -> JSON bonito, com quebras de linha e recuos (fácil de ler).
            JsonSerializerOptions opcoes = new JsonSerializerOptions();
            opcoes.WriteIndented = true;

            // PASSO 1 - Serialize: transforma o dicionário inteiro em UM texto JSON (uma string).
            //           Neste momento NADA foi gravado em disco. É só texto na memória.
            string json = JsonSerializer.Serialize(_tabelaClientes, opcoes);

            // PASSO 2 - WriteAllText: abre o arquivo, escreve o texto, FECHA o arquivo.
            //           Se o arquivo não existe, CRIA. Se já existe, SUBSTITUI tudo (apaga o antigo!).
            File.WriteAllText(_caminhoArquivoJson, json);
        }
        catch (Exception ex)
        {
            // ex.Message = descrição do erro, em texto.
            Console.WriteLine($"[ERRO AO SALVAR JSON]: {ex.Message}");
        }
    }

    // CARREGAR: arquivo -> texto JSON -> objeto C#  (leitura "NORMAL": tudo de uma vez)
    private void CarregarDeJson()
    {
        try
        {
            // Primeira execução: o arquivo ainda não existe. Não é erro, só não há o que carregar.
            if (!File.Exists(_caminhoArquivoJson))
            {
                return; // "return" em método void = sai do método agora
            }

            // PASSO 1 - ReadAllText: abre o arquivo, lê TUDO como uma única string, FECHA o arquivo.
            string json = File.ReadAllText(_caminhoArquivoJson);

            // PASSO 2 - Deserialize<T>: transforma o texto JSON de volta em objetos.
            // O <Dictionary<string, ClienteRecord>> diz QUAL tipo de objeto estamos reconstruindo.
            // Precisa ser um tipo CONCRETO (ClienteRecord). Com o molde abstract (PessoaRecord)
            // não funcionaria: ninguém consegue criar um objeto de um tipo abstract.
            Dictionary<string, ClienteRecord> dadosCarregados =
                JsonSerializer.Deserialize<Dictionary<string, ClienteRecord>>(json);

            // Se o arquivo estava vazio ou continha "null", o resultado é null.
            if (dadosCarregados != null)
            {
                // Copiamos item por item para o nosso dicionário (que é readonly: a etiqueta
                // não troca, mas o conteúdo pode receber itens).
                // Cada "item" é um par com .Key (chave) e .Value (valor).
                foreach (KeyValuePair<string, ClienteRecord> item in dadosCarregados)
                {
                    _tabelaClientes.Add(item.Key, item.Value);
                }
            }
        }
        catch (Exception ex)
        {
            // Entra aqui, por exemplo, se o JSON estiver com uma vírgula faltando.
            Console.WriteLine($"[AVISO AO CARREGAR ARQUIVO JSON]: {ex.Message}");
        }
    }

    // =====================================================================
    //  STREAMING: gravar e ler UMA LINHA DE CADA VEZ (historico.txt)
    // =====================================================================
    //
    //  NORMAL    (File.ReadAllText...)  = carrega o livro INTEIRO de uma vez para a memória.
    //  STREAMING (StreamReader...)      = lê o livro PÁGINA POR PÁGINA (linha por linha).
    //
    //  Streaming é o que se usa com arquivos GRANDES: a memória gasta é sempre pequena,
    //  não importa o tamanho do arquivo.
    //
    //  "using (...) { }" = quando o bloco terminar, o arquivo é FECHADO automaticamente,
    //  mesmo que dê erro no meio. (Na semana que vem vamos aprofundar o "using".)
    // =====================================================================

    // GRAVAR uma linha no final do arquivo de histórico.
    private void RegistrarHistorico(string acao)
    {
        try
        {
            // StreamWriter = "caneta" que escreve no arquivo.
            //   Segundo parâmetro "true" = APPEND: acrescenta no FINAL, sem apagar o que já existe.
            //   Se fosse "false" (ou omitido), apagaria o arquivo antigo a cada abertura!
            using (StreamWriter escritor = new StreamWriter(_caminhoHistorico, true))
            {
                // {DateTime.Now:dd/MM/yyyy HH:mm:ss} = data e hora formatadas (Etapa 3).
                // WriteLine escreve o texto e pula de linha (igual ao Console.WriteLine).
                escritor.WriteLine($"{DateTime.Now:dd/MM/yyyy HH:mm:ss} - {acao}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERRO AO GRAVAR HISTÓRICO]: {ex.Message}");
        }
    }

    // LER todas as linhas do histórico, uma de cada vez, e devolver numa lista.
    public List<string> LerHistorico()
    {
        List<string> linhas = new List<string>();

        // Guarda: sem arquivo, devolve a lista vazia.
        if (!File.Exists(_caminhoHistorico))
        {
            return linhas;
        }

        try
        {
            // StreamReader = "dedo" que acompanha a leitura, linha por linha.
            using (StreamReader leitor = new StreamReader(_caminhoHistorico))
            {
                // ReadLine devolve a PRÓXIMA linha. Quando acabar o arquivo, devolve null.
                string linha = leitor.ReadLine();

                while (linha != null)
                {
                    linhas.Add(linha);          // guarda a linha na lista
                    linha = leitor.ReadLine();  // avança para a próxima
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERRO AO LER HISTÓRICO]: {ex.Message}");
        }

        return linhas;
    }
}
